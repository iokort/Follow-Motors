using System.Text.Json;
using FollowMotors.Application.Features.Registro;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Registro.Modelos;
using MySqlConnector;
namespace FollowMotors.Infrastructure.Persistence.Repositories;

// SQL y control transaccional EN INFRASTRUCTURE. No se crea cliente sin moto.
public sealed class MySqlRegistroGuardadoRepository(string cadenaConexion) : IGuardadoRegistro, IGuardadoCuentaCliente
{
    public async Task<RegistroConfirmadoDto> GuardarAsync(DatosParaGuardar datos, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var transaccion = await conexion.BeginTransactionAsync(ct);
        try
        {
            // Revalidacion con bloqueos transaccionales: evita guardar un modelo,
            // variante o plan desactivados despues de la consulta del Handler.
            await VerificarCatalogoVigenteAsync(conexion, transaccion, datos, ct);
            var numero = await CrearOConsultarClienteAsync(conexion, transaccion, datos, ct);
            await InsertarMotocicletaAsync(conexion, transaccion, datos, ct);
            await InsertarPropiedadAsync(conexion, transaccion, datos, ct);
            if (datos.EstadoGarantia != "SIN_REGISTRO") await InsertarGarantiaAsync(conexion, transaccion, datos, ct);
            await InsertarAuditoriaAsync(conexion, transaccion, datos, ct);
            await transaccion.CommitAsync(ct);
            return new RegistroConfirmadoDto(datos.ClienteId, numero, datos.MotoId,
                datos.Vin, datos.EstadoGarantia, datos.UsuarioNuevoId.HasValue);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            throw new ConflictoRegistroException("VIN, cuenta o registro duplicado. Comprueba los datos.");
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    // Vincula una cuenta nueva a la ficha existente, sin crear otra motocicleta ni otra ficha.
    public async Task<Guid> ActivarAsync(Guid actorId, Guid clienteId, string correo, string hash, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var trx = await conexion.BeginTransactionAsync(ct);
        try
        {
            string nombre;
            await using (var buscar = NuevoComando(conexion, trx, """
                SELECT nombre, usuario_id FROM clientes WHERE id=@id AND activo=TRUE FOR UPDATE;
                """, ("@id", clienteId.ToString("D"))))
            await using (var lector = await buscar.ExecuteReaderAsync(ct))
            {
                if (!await lector.ReadAsync(ct)) throw new ExcepcionValidacion("El cliente no existe o esta inactivo.");
                if (!lector.IsDBNull(1)) throw new ConflictoRegistroException("La ficha ya tiene una cuenta vinculada.");
                nombre = lector.GetString(0);
            }
            var usuarioId = Guid.NewGuid();
            await using (var usuario = NuevoComando(conexion, trx, """
                INSERT INTO usuarios (id,nombre,correo,hash_password,activo) VALUES (@id,@nombre,@correo,@hash,TRUE);
                """, ("@id", usuarioId.ToString("D")), ("@nombre", nombre), ("@correo", correo), ("@hash", hash)))
                await usuario.ExecuteNonQueryAsync(ct);
            await using (var rol = NuevoComando(conexion, trx, """
                INSERT INTO usuarios_roles (usuario_id,rol_codigo) VALUES (@id,'CLIENTE');
                """, ("@id", usuarioId.ToString("D"))))
                await rol.ExecuteNonQueryAsync(ct);
            await using (var vincular = NuevoComando(conexion, trx, """
                UPDATE clientes SET usuario_id=@usuario WHERE id=@cliente AND usuario_id IS NULL;
                """, ("@usuario", usuarioId.ToString("D")), ("@cliente", clienteId.ToString("D"))))
                if (await vincular.ExecuteNonQueryAsync(ct) != 1)
                    throw new ConflictoRegistroException("No se pudo vincular la cuenta.");
            await using (var auditoria = NuevoComando(conexion, trx, """
                INSERT INTO auditoria (id,actor_tipo,actor_id,accion,entidad,entidad_id,detalle)
                VALUES (@id,'USUARIO',@actor,'CUENTA_CLIENTE_VINCULADA','clientes',@cliente,@detalle);
                """, ("@id", Guid.NewGuid().ToString("D")), ("@actor", actorId.ToString("D")),
                ("@cliente", clienteId.ToString("D")), ("@detalle", JsonSerializer.Serialize(new { UsuarioId = usuarioId }))))
                await auditoria.ExecuteNonQueryAsync(ct);
            await trx.CommitAsync(ct);
            return usuarioId;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            await trx.RollbackAsync(CancellationToken.None);
            throw new ConflictoRegistroException("Ese correo ya tiene una cuenta de acceso. Usa un correo propio y unico.");
        }
        catch
        {
            await trx.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static async Task VerificarCatalogoVigenteAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar d, CancellationToken ct)
    {
        await using (var modelo = NuevoComando(conexion, trx,
            "SELECT id FROM modelos_cfmoto WHERE id=@id AND activo=TRUE FOR SHARE;",
            ("@id", d.ModeloId)))
            if (await modelo.ExecuteScalarAsync(ct) is null)
                throw new ExcepcionValidacion("El modelo fue desactivado. Actualiza el catalogo.");

        if (d.VarianteId.HasValue)
        {
            await using var variante = NuevoComando(conexion, trx,
                "SELECT id FROM variantes_cfmoto WHERE id=@id AND modelo_id=@modelo AND activo=TRUE FOR SHARE;",
                ("@id", d.VarianteId.Value), ("@modelo", d.ModeloId));
            if (await variante.ExecuteScalarAsync(ct) is null)
                throw new ExcepcionValidacion("La variante fue desactivada o no corresponde al modelo.");
        }
        else
        {
            // Sin variante solo cuando no existen variantes activas del modelo.
            await using var variantes = NuevoComando(conexion, trx,
                "SELECT id FROM variantes_cfmoto WHERE modelo_id=@modelo AND activo=TRUE LIMIT 1 FOR SHARE;",
                ("@modelo", d.ModeloId));
            if (await variantes.ExecuteScalarAsync(ct) is not null)
                throw new ExcepcionValidacion("El modelo requiere seleccionar una variante activa.");
        }

        await using (var plan = NuevoComando(conexion, trx,
            "SELECT id FROM planes_mantenimiento WHERE id=@id AND activo=TRUE FOR SHARE;",
            ("@id", d.PlanId)))
            if (await plan.ExecuteScalarAsync(ct) is null)
                throw new ExcepcionValidacion("El plan fue desactivado. Actualiza el catalogo.");

        await using var etapas = NuevoComando(conexion, trx,
            "SELECT numero_etapa, meses_desde_compra FROM etapas_mantenimiento WHERE plan_id=@plan ORDER BY numero_etapa FOR SHARE;",
            ("@plan", d.PlanId));
        var encontradas = new List<(int Numero, int Meses)>();
        await using (var lector = await etapas.ExecuteReaderAsync(ct))
        {
            while (await lector.ReadAsync(ct))
                encontradas.Add((lector.GetInt32(0), lector.GetInt32(1)));
        }
        if (!encontradas.SequenceEqual(new[] { (1, 3), (2, 6), (3, 12) }))
            throw new ExcepcionValidacion("El plan de mantenimiento cambio. Actualiza y vuelve a intentarlo.");
    }

    private static async Task<long> CrearOConsultarClienteAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar datos, CancellationToken ct)
    {
        if (datos.ClienteExistenteId.HasValue)
        {
            await using var buscar = NuevoComando(conexion, trx, """
                SELECT numero_cliente FROM clientes WHERE id=@id AND activo=TRUE FOR UPDATE;
                """, ("@id", datos.ClienteId.ToString("D")));
            var numero = await buscar.ExecuteScalarAsync(ct);
            if (numero is null)
                throw new ExcepcionValidacion("El cliente seleccionado ya no esta disponible.");
            return Convert.ToInt64(numero);
        }
        if (datos.UsuarioNuevoId.HasValue)
        {
            await using var usuario = NuevoComando(conexion, trx, """
                INSERT INTO usuarios (id, nombre, correo, hash_password, activo)
                VALUES (@id, @nombre, @correo, @hash, TRUE);
                """, ("@id", datos.UsuarioNuevoId.Value.ToString("D")),
                ("@nombre", datos.NombreCliente), ("@correo", datos.CorreoCliente),
                ("@hash", datos.HashContrasena));
            await usuario.ExecuteNonQueryAsync(ct);
            await using var rol = NuevoComando(conexion, trx, """
                INSERT INTO usuarios_roles (usuario_id, rol_codigo) VALUES (@id,'CLIENTE');
                """, ("@id", datos.UsuarioNuevoId.Value.ToString("D")));
            await rol.ExecuteNonQueryAsync(ct);
        }
        await using (var cliente = NuevoComando(conexion, trx, """
            INSERT INTO clientes (id, usuario_id, nombre, telefono, correo_contacto, registrado_por)
            VALUES (@id, @usuario, @nombre, @telefono, @correo, @actor);
            """, ("@id", datos.ClienteId.ToString("D")),
            ("@usuario", datos.UsuarioNuevoId?.ToString("D")),
            ("@nombre", datos.NombreCliente), ("@telefono", datos.TelefonoCliente),
            ("@correo", datos.CorreoCliente), ("@actor", datos.ActorId.ToString("D"))))
            await cliente.ExecuteNonQueryAsync(ct);
        await using var obtenerNumero = NuevoComando(conexion, trx,
            "SELECT numero_cliente FROM clientes WHERE id=@id;",
            ("@id", datos.ClienteId.ToString("D")));
        return Convert.ToInt64(await obtenerNumero.ExecuteScalarAsync(ct));
    }

    private static async Task InsertarMotocicletaAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar d, CancellationToken ct)
    {
        // FOLLOW_MOTORS es el valor heredado del ENUM en V4; la interfaz muestra CFMOTO.
        var origenBd = d.Origen == "PRINCIPAL" ? "FOLLOW_MOTORS" : "OTRA_AGENCIA";
        await using var comando = NuevoComando(conexion, trx, """
            INSERT INTO motocicletas
              (id, modelo_id, variante_id, plan_id, vin, fecha_compra, origen, agencia_origen, registrada_por)
            VALUES (@id, @modelo, @variante, @plan, @vin, @compra, @origen, @agencia, @actor);
            """, ("@id", d.MotoId.ToString("D")), ("@modelo", d.ModeloId),
            ("@variante", d.VarianteId), ("@plan", d.PlanId), ("@vin", d.Vin),
            ("@compra", d.FechaCompra.ToDateTime(TimeOnly.MinValue)),
            ("@origen", origenBd), ("@agencia", d.AgenciaOrigen),
            ("@actor", d.ActorId.ToString("D")));
        await comando.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertarPropiedadAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar d, CancellationToken ct)
    {
        await using var comando = NuevoComando(conexion, trx, """
            INSERT INTO historial_propietarios
              (id, motocicleta_id, cliente_id, fecha_inicio, registrado_por)
            VALUES (@id,@moto,@cliente,@fecha,@actor);
            """, ("@id", Guid.NewGuid().ToString("D")),
            ("@moto", d.MotoId.ToString("D")), ("@cliente", d.ClienteId.ToString("D")),
            ("@fecha", d.FechaCompra.ToDateTime(TimeOnly.MinValue)),
            ("@actor", d.ActorId.ToString("D")));
        await comando.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertarGarantiaAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar d, CancellationToken ct)
    {
        await using var comando = NuevoComando(conexion, trx, """
            INSERT INTO garantias (id, motocicleta_id, estado)
            VALUES (@id,@moto,@estado);
            """, ("@id", Guid.NewGuid().ToString("D")),
            ("@moto", d.MotoId.ToString("D")), ("@estado", d.EstadoGarantia));
        await comando.ExecuteNonQueryAsync(ct);
    }

    private static async Task InsertarAuditoriaAsync(MySqlConnection conexion,
        MySqlTransaction trx, DatosParaGuardar d, CancellationToken ct)
    {
        var accion = d.ClienteExistenteId.HasValue ? "MOTO_ASIGNADA_CLIENTE" : "CLIENTE_Y_MOTO_CREADOS";
        var detalle = JsonSerializer.Serialize(new { d.Vin, d.ClienteId, d.ModeloId,
            d.EstadoGarantia, CuentaCreada = d.UsuarioNuevoId.HasValue });
        await using var comando = NuevoComando(conexion, trx, """
            INSERT INTO auditoria (id, actor_tipo, actor_id, accion, entidad, entidad_id, detalle)
            VALUES (@id,'USUARIO',@actor,@accion,'motocicletas',@moto,@detalle);
            """, ("@id", Guid.NewGuid().ToString("D")),
            ("@actor", d.ActorId.ToString("D")), ("@accion", accion),
            ("@moto", d.MotoId.ToString("D")), ("@detalle", detalle));
        await comando.ExecuteNonQueryAsync(ct);
    }

    private static MySqlCommand NuevoComando(MySqlConnection conexion,
        MySqlTransaction trx, string sql, params (string Nombre, object? Valor)[] parametros)
    {
        var comando = conexion.CreateCommand();
        comando.Transaction = trx;
        comando.CommandText = sql;
        foreach (var (nombre, valor) in parametros)
            comando.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        return comando;
    }
}

using FollowMotors.Application.Abstractions;
using FollowMotors.Domain.Entities;
using MySqlConnector;

namespace FollowMotors.Infrastructure.Persistence.Repositories;

// Este repositorio es la unica pieza del login que conoce las tablas de MySQL V4.
public sealed class MySqlUsuarioRepository(string cadenaConexion) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken)
    {
        return ObtenerUsuarioAsync("correo = @valor", correo, cancellationToken);
    }

    public Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return ObtenerUsuarioAsync("id = @valor", id.ToString("D"), cancellationToken);
    }

    private async Task<Usuario?> ObtenerUsuarioAsync(
        string condicion, string valor, CancellationToken cancellationToken)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(cancellationToken);

        await using var comando = conexion.CreateCommand();
        // 'condicion' es una de dos expresiones FIJAS definidas en esta clase.
        // El valor del usuario SIEMPRE se parametriza.
        comando.CommandText = $"""
            SELECT id, nombre, correo, hash_password, activo
            FROM usuarios WHERE {condicion} LIMIT 1;
            """;
        comando.Parameters.AddWithValue("@valor", valor);

        Guid id;
        string nombre, correo, hash;
        bool activo;
        await using (var lector = await comando.ExecuteReaderAsync(cancellationToken))
        {
            if (!await lector.ReadAsync(cancellationToken)) return null;
            id = lector.GetGuid(0);
            nombre = lector.GetString(1);
            correo = lector.GetString(2);
            hash = lector.GetString(3);
            activo = lector.GetBoolean(4);
        }

        // Solo roles activos. No se codifican los roles en el lenguaje C#.
        var roles = new List<string>();
        await using (var consultaRoles = conexion.CreateCommand())
        {
            consultaRoles.CommandText = """
                SELECT r.codigo
                FROM roles r
                INNER JOIN usuarios_roles ur ON ur.rol_codigo = r.codigo
                WHERE ur.usuario_id = @id AND r.activo = TRUE
                ORDER BY r.codigo;
                """;
            consultaRoles.Parameters.AddWithValue("@id", id.ToString("D"));
            await using var lector = await consultaRoles.ExecuteReaderAsync(cancellationToken);
            while (await lector.ReadAsync(cancellationToken))
                roles.Add(lector.GetString(0));
        }

        var permisos = new List<string>();
        await using (var consultaPermisos = conexion.CreateCommand())
        {
            consultaPermisos.CommandText = """
                SELECT DISTINCT p.codigo
                FROM permisos p
                INNER JOIN roles_permisos rp ON rp.permiso_codigo = p.codigo
                INNER JOIN roles r ON r.codigo = rp.rol_codigo AND r.activo = TRUE
                INNER JOIN usuarios_roles ur ON ur.rol_codigo = r.codigo
                WHERE ur.usuario_id = @id
                ORDER BY p.codigo;
                """;
            consultaPermisos.Parameters.AddWithValue("@id", id.ToString("D"));
            await using var lector = await consultaPermisos.ExecuteReaderAsync(cancellationToken);
            while (await lector.ReadAsync(cancellationToken))
                permisos.Add(lector.GetString(0));
        }

        return new Usuario(id, nombre, correo, hash, activo, roles, permisos);
    }

    public Task CrearPrimerGerenteAsync(string nombre,string correo,string hashContrasena,CancellationToken ct)
    {
        return CrearInicialAsync(nombre,correo,hashContrasena,"GERENTE",ct);
    }
    public Task CrearPrimerDirectorAsync(string nombre,string correo,string hashContrasena,CancellationToken ct)
    {
        return CrearInicialAsync(nombre,correo,hashContrasena,"DIRECTOR",ct);
    }
    private async Task CrearInicialAsync(
        string nombre, string correo, string hashContrasena, string rol, CancellationToken cancellationToken)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(cancellationToken);

        // Impide la carrera entre dos procesos que intenten crear el primer gerente.
        await using var bloqueo = conexion.CreateCommand();
        bloqueo.CommandText = "SELECT GET_LOCK('follow_motors_v4_primer_gerente', 10)";
        var obtenido = await bloqueo.ExecuteScalarAsync(cancellationToken);
        if (obtenido is null || Convert.ToInt32(obtenido) != 1)
            throw new InvalidOperationException("No se pudo obtener el bloqueo para inicializar el gerente.");

        try
        {
            await using var transaccion = await conexion.BeginTransactionAsync(cancellationToken);
            await using (var verificar = conexion.CreateCommand())
            {
                verificar.Transaction = transaccion;
                verificar.CommandText = rol=="GERENTE"?"SELECT COUNT(*) FROM usuarios":"SELECT COUNT(*) FROM usuarios_roles WHERE rol_codigo='DIRECTOR'";
                var total = Convert.ToInt64(await verificar.ExecuteScalarAsync(cancellationToken));
                if (total != 0)
                    throw new InvalidOperationException(
                        "Ya existe una cuenta inicial o usuarios en la base (para GERENTE).");
            }

            await using (var verificarRol = conexion.CreateCommand())
            {
                verificarRol.Transaction = transaccion;
                verificarRol.CommandText = "SELECT COUNT(*) FROM roles WHERE codigo=@rol AND activo=TRUE";
                verificarRol.Parameters.AddWithValue("@rol",rol);
                var total = Convert.ToInt64(await verificarRol.ExecuteScalarAsync(cancellationToken));
                if (total != 1)
                    throw new InvalidOperationException("Falta el rol de inicializacion activo.");
            }

            var id = Guid.NewGuid().ToString("D");
            await using (var insertarUsuario = conexion.CreateCommand())
            {
                insertarUsuario.Transaction = transaccion;
                insertarUsuario.CommandText = """
                    INSERT INTO usuarios (id, nombre, correo, hash_password, activo)
                    VALUES (@id, @nombre, @correo, @hash, TRUE);
                    """;
                insertarUsuario.Parameters.AddWithValue("@id", id);
                insertarUsuario.Parameters.AddWithValue("@nombre", nombre);
                insertarUsuario.Parameters.AddWithValue("@correo", correo);
                insertarUsuario.Parameters.AddWithValue("@hash", hashContrasena);
                await insertarUsuario.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (var asignarRol = conexion.CreateCommand())
            {
                asignarRol.Transaction = transaccion;
                asignarRol.CommandText = """
                    INSERT INTO usuarios_roles (usuario_id, rol_codigo)
                    VALUES (@id, @rol);
                    """;
                asignarRol.Parameters.AddWithValue("@id", id);
                asignarRol.Parameters.AddWithValue("@rol", rol);
                await asignarRol.ExecuteNonQueryAsync(cancellationToken);
            }

            if(rol=="DIRECTOR")
            {
                await MySqlComandos.Ejecutar(conexion,transaccion,cancellationToken,
                    "INSERT INTO auditoria(id,actor_tipo,actor_id,accion,entidad,entidad_id,detalle) VALUES(@id,'SISTEMA',NULL,'DIRECTOR_INICIAL_CREADO','usuarios',@usuario,JSON_OBJECT('rol','DIRECTOR'));",
                    ("@id",Guid.NewGuid().ToString("D")),("@usuario",id));
            }
            await transaccion.CommitAsync(cancellationToken);
        }
        finally
        {
            await using var liberar = conexion.CreateCommand();
            liberar.CommandText = "SELECT RELEASE_LOCK('follow_motors_v4_primer_gerente')";
            await liberar.ExecuteScalarAsync(CancellationToken.None);
        }
    }
}

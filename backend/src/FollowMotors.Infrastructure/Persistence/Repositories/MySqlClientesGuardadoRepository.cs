using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Clientes.Modelos;
using FollowMotors.Application.Features.Registro;
using MySqlConnector;
using FollowMotors.Domain.Registro;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlClientesGuardadoRepository(string cadenaConexion) : IGuardadoClientes
{
    public async Task<Guid> EditarClienteAsync(Guid actor, Guid id, EditarClienteDto d, CancellationToken ct)
    {
        await using var cn = new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx = await cn.BeginTransactionAsync(ct);
        object anterior;
        await using (var cmd = Crear(cn,trx,"SELECT nombre,telefono,correo_contacto FROM clientes WHERE id=@id AND activo=TRUE FOR UPDATE;",("@id",id.ToString("D"))))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            if (!await r.ReadAsync(ct)) throw new ExcepcionValidacion("Cliente inexistente o inactivo.");
            anterior = new { Nombre=r.GetString(0),Telefono=Texto(r,1),Correo=Texto(r,2) };
        }
        await Ejecutar(cn,trx,ct,"UPDATE clientes SET nombre=@nombre,telefono=@tel,correo_contacto=@correo WHERE id=@id;",("@nombre",d.Nombre),("@tel",d.Telefono),("@correo",d.Correo),("@id",id.ToString("D")));
        // El correo de inicio de sesion es independiente; no se modifica la identidad de una cuenta.
        await Auditar(cn,trx,actor,"CLIENTE_EDITADO","clientes",id,new { Anterior=anterior, Nuevo=d },ct);
        await trx.CommitAsync(ct); return id;
    }
    public async Task<Guid> EditarMotoAsync(Guid actor, Guid cliente, Guid id, EditarMotoDto d, CancellationToken ct)
    {
        await using var cn = new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx = await cn.BeginTransactionAsync(ct);
        var anterior = await BloquearMoto(cn,trx,cliente,id,ct);
        // Mantener inmutables los datos que alteran el historial si hay actividad.
        var cambiaIdentidad = ReglasEdicionMoto.CambiaIdentidad(anterior.FechaCompra, anterior.ModeloId, anterior.VarianteId, d.FechaCompra, d.ModeloId, d.VarianteId);
        if(cambiaIdentidad && await TieneActividad(cn,trx,id,ct)) throw new ConflictoRegistroException("La unidad tiene citas, trabajos o historial de garantia/propiedad. Solo se puede corregir el VIN; los demas datos requieren revision.");
        if(anterior.ModeloId != d.ModeloId || anterior.VarianteId != d.VarianteId) await ValidarCatalogo(cn,trx,d,ct);
        try
        {
            await Ejecutar(cn,trx,ct,"UPDATE motocicletas SET vin=@vin,modelo_id=@modelo,variante_id=@variante,fecha_compra=@fecha WHERE id=@id;",("@vin",d.Vin),("@modelo",d.ModeloId),("@variante",d.VarianteId),("@fecha",d.FechaCompra.ToDateTime(TimeOnly.MinValue)),("@id",id.ToString("D")));
            if (anterior.FechaCompra != d.FechaCompra)
                await Ejecutar(cn,trx,ct,"UPDATE historial_propietarios SET fecha_inicio=@fecha WHERE motocicleta_id=@id AND fecha_fin IS NULL;",("@fecha",d.FechaCompra.ToDateTime(TimeOnly.MinValue)),("@id",id.ToString("D")));
            await Auditar(cn,trx,actor,"MOTOCICLETA_EDITADA","motocicletas",id,new { ClienteId=cliente,Anterior=anterior,Nuevo=d },ct);
            await trx.CommitAsync(ct); return id;
        }
        catch(MySqlException ex) when(ex.Number==1062) { throw new ConflictoRegistroException("El VIN pertenece a otra motocicleta."); }
    }
    public async Task<Guid> RegistrarServicioAsync(Guid actor, Guid cliente, Guid moto, ServicioTallerDto d, CancellationToken ct)
    {
        await using var cn = new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx = await cn.BeginTransactionAsync(ct);
        var anterior = await BloquearMoto(cn,trx,cliente,moto,ct);
        if(!ReglasEdicionMoto.FechaServicioPermitida(d.Fecha, anterior.FechaCompra)) throw new ExcepcionValidacion("El servicio no puede preceder la compra.");
        if(await Escalar(cn,trx,ct,"""
            SELECT u.id FROM usuarios u JOIN usuarios_roles ur ON ur.usuario_id=u.id JOIN roles r ON r.codigo=ur.rol_codigo
            WHERE u.id=@id AND u.activo=TRUE AND r.activo=TRUE AND r.codigo='MECANICO' FOR SHARE;
            """,("@id",d.TecnicoId.ToString("D"))) is null) throw new ExcepcionValidacion("Selecciona un tecnico activo.");
        var id = Guid.NewGuid();
        await Ejecutar(cn,trx,ct,"""
            INSERT INTO trabajos (id,motocicleta_id,tipo,mecanico_id,fecha_realizacion,kilometraje_informativo,descripcion,estado,validador_id,fecha_validacion_utc)
            VALUES (@id,@moto,'OTRO',@tecnico,@fecha,@km,@descripcion,'APROBADO',@actor,UTC_TIMESTAMP(6));
            """,("@id",id.ToString("D")),("@moto",moto.ToString("D")),("@tecnico",d.TecnicoId.ToString("D")),("@fecha",d.Fecha.ToDateTime(TimeOnly.MinValue)),("@km",d.Kilometraje),("@descripcion",d.Descripcion),("@actor",actor.ToString("D")));
        await Auditar(cn,trx,actor,"SERVICIO_TALLER_APROBADO","trabajos",id,new { MotoId=moto, d.TecnicoId,d.Fecha,d.Kilometraje },ct);
        await trx.CommitAsync(ct); return id;
    }
    private static async Task<EditarMotoDto> BloquearMoto(MySqlConnection cn, MySqlTransaction trx, Guid cliente, Guid id, CancellationToken ct)
    {
        await using var cmd = Crear(cn,trx,"""
            SELECT m.vin,m.modelo_id,m.variante_id,m.fecha_compra FROM motocicletas m
            JOIN historial_propietarios h ON h.motocicleta_id=m.id AND h.fecha_fin IS NULL
            JOIN clientes c ON c.id=h.cliente_id AND c.activo=TRUE
            WHERE m.id=@id AND h.cliente_id=@cliente AND m.estado='ACTIVA' FOR UPDATE;
            """,("@id",id.ToString("D")),("@cliente",cliente.ToString("D")));
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if(!await r.ReadAsync(ct)) throw new ExcepcionValidacion("La motocicleta no pertenece al cliente activo.");
        return new(r.GetString(0),r.GetUInt64(1),r.IsDBNull(2)?null:r.GetUInt64(2),DateOnly.FromDateTime(r.GetDateTime(3)));
    }
    private static async Task<bool> TieneActividad(MySqlConnection cn, MySqlTransaction trx, Guid id, CancellationToken ct)
    {
        return Convert.ToBoolean(await Escalar(cn,trx,ct,"""
        SELECT EXISTS(SELECT 1 FROM trabajos WHERE motocicleta_id=@id) OR EXISTS(SELECT 1 FROM citas WHERE motocicleta_id=@id)
          OR EXISTS(SELECT 1 FROM historial_propietarios WHERE motocicleta_id=@id AND fecha_fin IS NOT NULL)
          OR EXISTS(SELECT 1 FROM garantias g JOIN decisiones_garantia d ON d.garantia_id=g.id WHERE g.motocicleta_id=@id);
        """,("@id",id.ToString("D"))));
    }
    private static async Task ValidarCatalogo(MySqlConnection cn, MySqlTransaction trx, EditarMotoDto d, CancellationToken ct)
    {
        if(await Escalar(cn,trx,ct,"SELECT id FROM modelos_cfmoto WHERE id=@modelo AND activo=TRUE FOR SHARE;",("@modelo",d.ModeloId)) is null) throw new ExcepcionValidacion("Modelo inactivo.");
        if(d.VarianteId.HasValue)
        {
            if(await Escalar(cn,trx,ct,"SELECT id FROM variantes_cfmoto WHERE modelo_id=@modelo AND id=@variante AND activo=TRUE FOR SHARE;",("@modelo",d.ModeloId),("@variante",d.VarianteId)) is null) throw new ExcepcionValidacion("La variante no pertenece al modelo activo.");
        }
        else if(await Escalar(cn,trx,ct,"SELECT id FROM variantes_cfmoto WHERE modelo_id=@modelo AND activo=TRUE LIMIT 1 FOR SHARE;",("@modelo",d.ModeloId)) is not null) throw new ExcepcionValidacion("Selecciona una variante.");
    }
}

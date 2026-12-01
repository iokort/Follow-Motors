using System.Data;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Clientes.Modelos;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlDirectorioConsultasRepository(string cadenaConexion) : IConsultaDirectorio
{
    public async Task<DatosDirectorioDto> ObtenerAsync(CancellationToken ct)
    {
        await using var cn = new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx = await cn.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var clientes = new List<FichaClienteDto>();
        await using (var cmd = Crear(cn, trx, """
            SELECT c.id,c.numero_cliente,c.nombre,c.correo_contacto,c.telefono,u.correo,COALESCE(u.activo,FALSE)
            FROM clientes c LEFT JOIN usuarios u ON u.id=c.usuario_id WHERE c.activo=TRUE ORDER BY c.numero_cliente;
            """))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) clientes.Add(new(r.GetGuid(0),r.GetInt64(1),r.GetString(2),Texto(r,3),Texto(r,4),Texto(r,5),r.GetBoolean(6),[]));
        var motos = await MySqlPanelClienteConsultasRepository.ObtenerMotosAsync(cn,trx,null,ct);
        await MySqlPanelClienteConsultasRepository.CargarHistorialAsync(cn,trx,null,motos,ct);
        await MySqlPanelClienteConsultasRepository.CargarCitasAsync(cn,trx,null,motos,ct);
        var unidades = new List<UnidadConsultadaDto>();
        await using (var cmd = Crear(cn,trx,"""
            SELECT h.cliente_id,m.id,m.modelo_id,m.variante_id,
              NOT EXISTS (SELECT 1 FROM trabajos t WHERE t.motocicleta_id=m.id)
              AND NOT EXISTS (SELECT 1 FROM citas a WHERE a.motocicleta_id=m.id)
              AND NOT EXISTS (SELECT 1 FROM historial_propietarios hp WHERE hp.motocicleta_id=m.id AND hp.fecha_fin IS NOT NULL)
              AND NOT EXISTS (SELECT 1 FROM garantias g JOIN decisiones_garantia d ON d.garantia_id=g.id WHERE g.motocicleta_id=m.id)
            FROM historial_propietarios h JOIN clientes c ON c.id=h.cliente_id AND c.activo=TRUE
            JOIN motocicletas m ON m.id=h.motocicleta_id AND m.estado='ACTIVA' WHERE h.fecha_fin IS NULL;
            """))
        await using (var r = await cmd.ExecuteReaderAsync(ct))
            while (await r.ReadAsync(ct)) if(motos.TryGetValue(r.GetGuid(1),out var moto)) unidades.Add(new(r.GetGuid(0),r.GetUInt64(2),r.IsDBNull(3)?null:r.GetUInt64(3),r.GetBoolean(4),moto));
        await trx.CommitAsync(ct);
        return new(clientes,unidades);
    }
    public async Task<IReadOnlyList<TecnicoDto>> TecnicosAsync(CancellationToken ct)
    {
        await using var cn = new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var cmd = Crear(cn,null,"""
            SELECT u.id,u.nombre FROM usuarios u JOIN usuarios_roles ur ON ur.usuario_id=u.id
            JOIN roles r ON r.codigo=ur.rol_codigo WHERE u.activo=TRUE AND r.activo=TRUE AND r.codigo='MECANICO' ORDER BY u.nombre;
            """);
        await using var lector = await cmd.ExecuteReaderAsync(ct);
        var datos = new List<TecnicoDto>(); while(await lector.ReadAsync(ct)) datos.Add(new(lector.GetGuid(0),lector.GetString(1))); return datos;
    }
}

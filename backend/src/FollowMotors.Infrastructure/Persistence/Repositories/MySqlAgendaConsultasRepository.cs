using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Agenda.Modelos;
using MySqlConnector;
using FollowMotors.Domain.Agenda;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlAgendaConsultasRepository(string cadenaConexion) : IConsultaAgenda
{
    public Task<IReadOnlyList<CitaDto>> ListarAsync(DateOnly desde,DateOnly hasta,CancellationToken ct)
    {
        return ConsultarAsync(desde,hasta,false,ct);
    }
    public Task<IReadOnlyList<CitaDto>> PendientesAsync(CancellationToken ct)
    {
        return ConsultarAsync(null,null,true,ct);
    }
    private async Task<IReadOnlyList<CitaDto>> ConsultarAsync(DateOnly? desde,DateOnly? hasta,bool pendientes,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var cmd=Crear(cn,null,"""
            SELECT a.id,a.motocicleta_id,m.vin,COALESCE(c.nombre,a.contacto_externo,'Sin propietario actual'),COALESCE(c.telefono,a.telefono_externo),
             CASE WHEN a.tipo_motocicleta='CFMOTO' THEN 'CFMOTO' ELSE a.marca_externa END,COALESCE(mo.nombre,a.modelo_externo),a.inicio_local,a.duracion_minutos,a.motivo,a.estado,a.tipo_servicio,
             t.id,t.estado,u.nombre,t.fecha_realizacion,t.kilometraje_informativo,t.descripcion,t.observaciones,
             COALESCE(GREATEST(DATEDIFF(t.fecha_realizacion,DATE_ADD(m.fecha_compra, INTERVAL e.meses_desde_compra MONTH)),0),0),t.mecanico_id,SHA2(t.evidencia_foto,256),t.entregada_utc
            FROM citas a LEFT JOIN motocicletas m ON m.id=a.motocicleta_id LEFT JOIN modelos_cfmoto mo ON mo.id=m.modelo_id
            LEFT JOIN historial_propietarios h ON h.motocicleta_id=m.id AND h.fecha_fin IS NULL LEFT JOIN clientes c ON c.id=h.cliente_id
            LEFT JOIN trabajos t ON t.cita_id=a.id LEFT JOIN usuarios u ON u.id=t.mecanico_id LEFT JOIN etapas_mantenimiento e ON e.id=t.etapa_id
            WHERE (@pendientes=TRUE AND t.estado='PENDIENTE') OR (@pendientes=FALSE AND a.inicio_local>=@desde AND a.inicio_local<@hasta)
            ORDER BY a.inicio_local,a.id;
            """,("@desde",desde?.ToDateTime(TimeOnly.MinValue)),("@hasta",hasta?.AddDays(1).ToDateTime(TimeOnly.MinValue)),("@pendientes",pendientes));
        var citas=new List<CitaDto>(); await using var r=await cmd.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct)) citas.Add(new(r.GetGuid(0),r.IsDBNull(1)?null:r.GetGuid(1),Texto(r,2),r.GetString(3),Texto(r,4),r.GetString(5),r.GetString(6),r.GetDateTime(7),r.GetInt32(8),r.GetString(9),r.GetString(10),r.GetString(11),ReglasCita.PuntosCarga(r.GetString(11)),
            r.IsDBNull(12)?null:new FollowMotors.Application.Features.Taller.Modelos.TrabajoDto(r.GetGuid(12),r.GetString(13),r.GetString(14),DateOnly.FromDateTime(r.GetDateTime(15)),r.GetUInt32(16),r.GetString(17),Texto(r,18),r.GetInt32(19),r.GetGuid(20),Texto(r,21),r.IsDBNull(22)?null:DateTime.SpecifyKind(r.GetDateTime(22),DateTimeKind.Utc))));
        return citas;
    }
    public async Task<IReadOnlyList<UnidadAgendaDto>> UnidadesAsync(CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var cmd=Crear(cn,null,"""
            SELECT m.id,m.vin,mo.nombre,c.nombre,c.numero_cliente,c.telefono,
             (SELECT MIN(e.numero_etapa) FROM etapas_mantenimiento e
              WHERE e.plan_id=m.plan_id AND EXISTS (SELECT 1 FROM garantias g WHERE g.motocicleta_id=m.id AND g.estado='VIGENTE') AND NOT EXISTS (SELECT 1 FROM trabajos t WHERE t.motocicleta_id=m.id AND t.etapa_id=e.id AND t.estado='APROBADO')),
             EXISTS(SELECT 1 FROM citas a WHERE a.motocicleta_id=m.id AND a.estado IN ('PROGRAMADA','CONFIRMADA') AND a.tipo_servicio IN ('PRIMER_SERVICIO','SEGUNDO_SERVICIO','TERCER_SERVICIO'))
            FROM motocicletas m JOIN modelos_cfmoto mo ON mo.id=m.modelo_id
            JOIN historial_propietarios h ON h.motocicleta_id=m.id AND h.fecha_fin IS NULL
            JOIN clientes c ON c.id=h.cliente_id AND c.activo=TRUE
            WHERE m.estado='ACTIVA' ORDER BY c.nombre,m.vin;
            """);
        var unidades=new List<UnidadAgendaDto>(); await using var r=await cmd.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct)) unidades.Add(new(r.GetGuid(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt64(4),Texto(r,5),r.IsDBNull(6)?null:r.GetInt32(6),r.GetBoolean(7)));
        return unidades;
    }
}

using System.Data;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;

public sealed class MySqlPanelClienteConsultasRepository(string cadenaConexion) : IConsultaPanelCliente
{
    public async Task<DatosPanelClienteDto> ObtenerAsync(Guid usuarioId, CancellationToken ct)
    {
        if (usuarioId == Guid.Empty) throw new ArgumentException("Usuario invalido.");
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        // Misma instantanea de datos para perfil, propiedad actual y trabajos aprobados.
        await using var trx = await conexion.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var perfil = await ObtenerPerfilAsync(conexion, trx, usuarioId, ct);
        var motos = await ObtenerMotosAsync(conexion, trx, usuarioId, ct);
        await CargarHistorialAsync(conexion, trx, usuarioId, motos, ct);
        await CargarCitasAsync(conexion, trx, usuarioId, motos, ct);
        await trx.CommitAsync(ct);
        return new DatosPanelClienteDto(perfil, motos.Values.ToArray());
    }

    private static async Task<PerfilClienteDto?> ObtenerPerfilAsync(MySqlConnection conexion,
        MySqlTransaction trx, Guid usuarioId, CancellationToken ct)
    {
        await using var consulta = CrearConsulta(conexion, trx, usuarioId, """
            SELECT numero_cliente, nombre FROM clientes WHERE usuario_id=@usuario AND activo=TRUE;
            """);
        await using var lector = await consulta.ExecuteReaderAsync(ct);
        return await lector.ReadAsync(ct) ? new PerfilClienteDto(lector.GetInt64(0), lector.GetString(1)) : null;
    }

    internal static async Task<Dictionary<Guid, MotoConsultadaDto>> ObtenerMotosAsync(MySqlConnection conexion,
        MySqlTransaction trx, Guid? usuarioId, CancellationToken ct)
    {
        await using var consulta = CrearConsulta(conexion, trx, usuarioId, """
            SELECT m.id, m.vin, mo.nombre, mo.codigo, v.nombre, v.codigo, m.fecha_compra,
                   m.origen, m.agencia_origen, g.estado, e.id, e.numero_etapa,
                   e.meses_desde_compra, e.dias_aviso, e.nombre
            FROM clientes c
            JOIN historial_propietarios h ON h.cliente_id=c.id AND h.fecha_fin IS NULL
            JOIN motocicletas m ON m.id=h.motocicleta_id AND m.estado='ACTIVA'
            JOIN modelos_cfmoto mo ON mo.id=m.modelo_id
            LEFT JOIN variantes_cfmoto v ON v.id=m.variante_id AND v.modelo_id=m.modelo_id
            LEFT JOIN garantias g ON g.motocicleta_id=m.id
            LEFT JOIN etapas_mantenimiento e ON e.plan_id=m.plan_id
            WHERE (@usuario IS NULL OR c.usuario_id=@usuario) AND c.activo=TRUE
            ORDER BY m.fecha_compra DESC, m.id, e.numero_etapa;
            """);
        var motos = new Dictionary<Guid, MotoConsultadaDto>();
        await using var lector = await consulta.ExecuteReaderAsync(ct);
        while (await lector.ReadAsync(ct))
        {
            var id = lector.GetGuid(0);
            if (!motos.TryGetValue(id, out var moto))
            {
                moto = new MotoConsultadaDto(id, lector.GetString(1), lector.GetString(2), lector.GetString(3),
                    Texto(lector, 4), Texto(lector, 5), DateOnly.FromDateTime(lector.GetDateTime(6)),
                    lector.GetString(7), Texto(lector, 8), Texto(lector, 9) ?? "SIN_REGISTRO", [], [], []);
                motos.Add(id, moto);
            }
            if (!lector.IsDBNull(10))
                moto.Etapas.Add(new EtapaMotoDto(lector.GetUInt64(10), lector.GetInt32(11),
                    lector.GetInt32(12), lector.GetInt32(13), lector.GetString(14)));
        }
        return motos;
    }

    internal static async Task CargarHistorialAsync(MySqlConnection conexion, MySqlTransaction trx,
        Guid? usuarioId, Dictionary<Guid, MotoConsultadaDto> motos, CancellationToken ct)
    {
        await using var consulta = CrearConsulta(conexion, trx, usuarioId, """
            SELECT m.id, t.id, t.etapa_id, COALESCE(e.nombre,
                   CASE WHEN t.tipo='POST_GARANTIA' THEN 'Mantenimiento posterior' ELSE 'Servicio de taller' END),
                   t.fecha_realizacion, t.kilometraje_informativo, t.descripcion, t.entregada_utc
            FROM clientes c
            JOIN historial_propietarios h ON h.cliente_id=c.id AND h.fecha_fin IS NULL
            JOIN motocicletas m ON m.id=h.motocicleta_id AND m.estado='ACTIVA'
            JOIN trabajos t ON t.motocicleta_id=m.id AND t.estado='APROBADO'
            LEFT JOIN etapas_mantenimiento e ON e.id=t.etapa_id AND e.plan_id=m.plan_id
            WHERE (@usuario IS NULL OR c.usuario_id=@usuario) AND c.activo=TRUE
              AND (t.tipo<>'GARANTIA' OR e.id IS NOT NULL)
            ORDER BY t.fecha_realizacion DESC, t.id;
            """);
        await using var lector = await consulta.ExecuteReaderAsync(ct);
        while (await lector.ReadAsync(ct))
            if (motos.TryGetValue(lector.GetGuid(0), out var moto))
                moto.Historial.Add(new HistorialServicioDto(lector.GetGuid(1),
                    lector.IsDBNull(2) ? null : lector.GetUInt64(2), lector.GetString(3),
                    DateOnly.FromDateTime(lector.GetDateTime(4)), lector.GetUInt32(5), Texto(lector, 6), lector.IsDBNull(7)?null:DateTime.SpecifyKind(lector.GetDateTime(7),DateTimeKind.Utc)));
    }

    internal static async Task CargarCitasAsync(MySqlConnection conexion, MySqlTransaction trx,
        Guid? usuarioId, Dictionary<Guid,MotoConsultadaDto> motos, CancellationToken ct)
    {
        await using var consulta = CrearConsulta(conexion,trx,usuarioId,"""
            SELECT a.motocicleta_id,a.tipo_servicio,a.inicio_local,COALESCE(t.estado,a.estado)
            FROM citas a JOIN historial_propietarios h ON h.motocicleta_id=a.motocicleta_id AND h.fecha_fin IS NULL
            JOIN clientes c ON c.id=h.cliente_id AND c.activo=TRUE
            LEFT JOIN trabajos t ON t.cita_id=a.id
            WHERE (@usuario IS NULL OR c.usuario_id=@usuario) AND a.estado IN ('PROGRAMADA','CONFIRMADA')
              AND a.tipo_servicio IN ('PRIMER_SERVICIO','SEGUNDO_SERVICIO','TERCER_SERVICIO') ORDER BY a.inicio_local;
            """);
        await using var r=await consulta.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct))
            if(motos.TryGetValue(r.GetGuid(0),out var moto) && FollowMotors.Domain.Agenda.ReglasCita.NumeroEtapa(r.GetString(1)) is int numero)
                moto.Citas.Add(new(numero,r.GetDateTime(2),r.GetString(3)));
    }

    private static MySqlCommand CrearConsulta(MySqlConnection conexion, MySqlTransaction trx, Guid? usuarioId, string sql)
    {
        return Crear(conexion, trx, sql, ("@usuario", usuarioId?.ToString("D")));
    }
}

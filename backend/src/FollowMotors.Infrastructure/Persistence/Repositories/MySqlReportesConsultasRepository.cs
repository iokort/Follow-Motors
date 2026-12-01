using System.Data;
using FollowMotors.Application.Common;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Reportes.Modelos;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlReportesConsultasRepository(string cadenaConexion):IConsultaReportes
{
    public async Task<ReporteDto> ObtenerAsync(DateOnly desde,DateOnly hasta,Guid? mecanico,CancellationToken ct)
    {
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var zona = FechaAgencia.Zona;
        var utcInicio = TimeZoneInfo.ConvertTimeToUtc(inicio, zona);
        var utcFin = TimeZoneInfo.ConvertTimeToUtc(fin, zona);
        await using var cn = new MySqlConnection(cadenaConexion);
        await cn.OpenAsync(ct);
        await using var trx = await cn.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);

        MySqlCommand Consulta(string sql)
        {
            return Crear(cn, trx, sql,
                ("@inicio", inicio),
                ("@fin", fin),
                ("@utcInicio", utcInicio),
                ("@utcFin", utcFin),
                ("@tecnico", mecanico?.ToString("D")));
        }
        async Task<List<T>> Leer<T>(string sql, Func<MySqlDataReader, T> mapearFila)
        {
            await using var cmd = Consulta(sql);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            var datos = new List<T>();
            while (await r.ReadAsync(ct))
            {
                datos.Add(mapearFila(r));
            }
            return datos;
        }
        var actividad = await Leer<ActividadTrabajoDto>("""
            SELECT t.id,t.mecanico_id,u.nombre,t.fecha_realizacion,
                   CASE WHEN e.numero_etapa=1 THEN 'PRIMER_SERVICIO' WHEN e.numero_etapa=2 THEN 'SEGUNDO_SERVICIO' WHEN e.numero_etapa=3 THEN 'TERCER_SERVICIO'
                        ELSE COALESCE(a.tipo_servicio,CASE WHEN t.tipo='POST_GARANTIA' THEN 'MANTENIMIENTO' ELSE 'GENERAL' END) END,
                   COALESCE(mo.nombre,CONCAT(a.marca_externa,' ',a.modelo_externo),'Sin modelo'),t.estado,t.entregada_utc IS NOT NULL
            FROM trabajos t JOIN usuarios u ON u.id=t.mecanico_id LEFT JOIN citas a ON a.id=t.cita_id
            LEFT JOIN motocicletas m ON m.id=t.motocicleta_id LEFT JOIN modelos_cfmoto mo ON mo.id=m.modelo_id
            LEFT JOIN etapas_mantenimiento e ON e.id=t.etapa_id
            WHERE t.fecha_realizacion>=@inicio AND t.fecha_realizacion<@fin AND (@tecnico IS NULL OR t.mecanico_id=@tecnico)
            ORDER BY t.fecha_realizacion DESC,t.id;
            """, MapearActividad);
        // El mecanico solo recibe sus propios trabajos, sin inventario ni otros perfiles.
        if (mecanico.HasValue)
        {
            await trx.CommitAsync(ct);
            return new ReporteDto(actividad, [], [], [], [], 0, 0);
        }
        var modelos = await Leer<ModeloReporteDto>("""
            SELECT mo.nombre,COUNT(*),CAST(SUM(m.estado='ACTIVA') AS SIGNED),CAST(SUM(m.creada_utc>=@utcInicio AND m.creada_utc<@utcFin) AS SIGNED)
            FROM motocicletas m JOIN modelos_cfmoto mo ON mo.id=m.modelo_id GROUP BY mo.id,mo.nombre ORDER BY COUNT(*) DESC,mo.nombre;
            """, MapearModelo);
        var citas = await Leer<ConteoReporteDto>("SELECT estado,COUNT(*) FROM citas WHERE inicio_local>=@inicio AND inicio_local<@fin GROUP BY estado ORDER BY estado;", MapearConteo);
        var garantias = await Leer<ConteoReporteDto>("SELECT COALESCE(g.estado,'SIN_REGISTRO'),COUNT(*) FROM motocicletas m LEFT JOIN garantias g ON g.motocicleta_id=m.id WHERE m.estado='ACTIVA' GROUP BY COALESCE(g.estado,'SIN_REGISTRO');", MapearConteo);
        var clientes = await Leer<(long, long)>("SELECT CAST(COALESCE(SUM(activo=TRUE),0) AS SIGNED),CAST(COALESCE(SUM(creado_utc>=@utcInicio AND creado_utc<@utcFin),0) AS SIGNED) FROM clientes;", MapearClientes);
        var perfiles = await Leer<PerfilReporteDto>("""
            SELECT u.id,u.nombre,ur.rol_codigo,
              (SELECT COUNT(*) FROM clientes c WHERE c.registrado_por=u.id AND c.creado_utc>=@utcInicio AND c.creado_utc<@utcFin),
              (SELECT COUNT(*) FROM motocicletas m WHERE m.registrada_por=u.id AND m.creada_utc>=@utcInicio AND m.creada_utc<@utcFin),
              (SELECT COUNT(*) FROM citas a WHERE a.registrada_por=u.id AND a.creada_utc>=@utcInicio AND a.creada_utc<@utcFin),
              (SELECT COUNT(*) FROM auditoria b WHERE b.actor_id=u.id AND b.accion IN ('TRABAJO_APROBADO','SERVICIO_TALLER_APROBADO') AND b.fecha_utc>=@utcInicio AND b.fecha_utc<@utcFin),
              (SELECT COUNT(*) FROM auditoria b WHERE b.actor_id=u.id AND b.accion='TRABAJO_RECHAZADO' AND b.fecha_utc>=@utcInicio AND b.fecha_utc<@utcFin),
              0,0,0
            FROM usuarios u JOIN usuarios_roles ur ON ur.usuario_id=u.id WHERE ur.rol_codigo IN ('DIRECTOR','GERENTE','MECANICO')
            ORDER BY ur.rol_codigo,u.nombre,u.id;
            """, MapearPerfil);
        perfiles.AddRange(await Leer<PerfilReporteDto>("""
            SELECT c.id,CONCAT('FM-',LPAD(c.numero_cliente,GREATEST(4,CHAR_LENGTH(c.numero_cliente)),'0'),' · ',c.nombre),'CLIENTE',0,0,0,0,0,
              (SELECT COUNT(*) FROM historial_propietarios h JOIN motocicletas m ON m.id=h.motocicleta_id WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL AND m.estado='ACTIVA'),
              (SELECT COUNT(*) FROM historial_propietarios h JOIN trabajos t ON t.motocicleta_id=h.motocicleta_id WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL AND t.fecha_realizacion>=@inicio AND t.fecha_realizacion<@fin AND t.estado='APROBADO'),
              (SELECT COUNT(*) FROM historial_propietarios h JOIN citas a ON a.motocicleta_id=h.motocicleta_id WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL AND a.inicio_local>=@inicio AND a.inicio_local<@fin AND a.estado<>'CANCELADA')
            FROM clientes c ORDER BY c.nombre,c.id;
            """, MapearPerfil));
        await trx.CommitAsync(ct);
        return new ReporteDto(actividad, modelos, citas, garantias, perfiles,
            clientes[0].Item1, clientes[0].Item2);
    }
    private static ActividadTrabajoDto MapearActividad(MySqlDataReader r)
    {
        return new ActividadTrabajoDto(r.GetGuid(0), r.GetGuid(1), r.GetString(2),
            DateOnly.FromDateTime(r.GetDateTime(3)), r.GetString(4), r.GetString(5),
            r.GetString(6), r.GetBoolean(7));
    }

    private static ModeloReporteDto MapearModelo(MySqlDataReader r)
    {
        return new ModeloReporteDto(r.GetString(0), r.GetInt64(1), r.GetInt64(2), r.GetInt64(3));
    }

    private static ConteoReporteDto MapearConteo(MySqlDataReader r)
    {
        return new ConteoReporteDto(r.GetString(0), r.GetInt64(1));
    }

    private static (long, long) MapearClientes(MySqlDataReader r)
    {
        return (r.GetInt64(0), r.GetInt64(1));
    }

    private static PerfilReporteDto MapearPerfil(MySqlDataReader r)
    {
        return new PerfilReporteDto(r.GetGuid(0), r.GetString(1), r.GetString(2),
            r.GetInt64(3), r.GetInt64(4), r.GetInt64(5), r.GetInt64(6),
            r.GetInt64(7), r.GetInt64(8), r.GetInt64(9), r.GetInt64(10));
    }
}

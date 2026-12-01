using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Agenda.Modelos;
using FollowMotors.Application.Features.Registro;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlAgendaGuardadoRepository(string cadenaConexion) : IGuardadoAgenda
{
    public async Task<Guid> CrearAsync(Guid actor,NuevaCitaDto d,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted,ct);
        var id=Guid.NewGuid();
        if(d.MotocicletaId is Guid moto) { await BloquearMoto(cn,trx,moto,ct); await VerificarHorario(cn,trx,moto,id,d.InicioLocal,d.DuracionMinutos,ct); }
        await MySqlEtapasCita.VerificarAsync(cn,trx,d.MotocicletaId,id,d.TipoServicio,ct);
        await Ejecutar(cn,trx,ct,"""
            INSERT INTO citas (id,tipo_motocicleta,motocicleta_id,marca_externa,modelo_externo,contacto_externo,telefono_externo,inicio_local,duracion_minutos,motivo,tipo_servicio,registrada_por)
            VALUES (@id,@tipo,@moto,@marca,@modelo,@contacto,@telefono,@inicio,@duracion,@motivo,@servicio,@actor);
            """,("@id",id.ToString("D")),("@tipo",d.MotocicletaId.HasValue?"CFMOTO":"EXTERNA"),("@moto",d.MotocicletaId?.ToString("D")),("@marca",d.MarcaExterna),("@modelo",d.ModeloExterno),("@contacto",d.ContactoExterno),("@telefono",d.TelefonoExterno),("@inicio",d.InicioLocal),("@duracion",d.DuracionMinutos),("@motivo",d.Motivo),("@servicio",d.TipoServicio),("@actor",actor.ToString("D")));
        await Auditar(cn,trx,actor,"CITA_PROGRAMADA","citas",id,new { d.MotocicletaId,d.InicioLocal,d.DuracionMinutos,d.TipoServicio },ct);
        await trx.CommitAsync(ct); return id;
    }
    public async Task<Guid> CambiarAsync(Guid actor,Guid id,CambiarCitaDto d,string nuevo,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted,ct);
        // Orden de bloqueo: moto antes que cita para evitar carreras con altas y reprogramaciones.
        var valor=await Escalar(cn,trx,ct,"SELECT motocicleta_id FROM citas WHERE id=@id;",("@id",id.ToString("D")));
        if(valor is null) throw new ExcepcionValidacion("Cita inexistente.");
        Guid? moto=valor==DBNull.Value?null:valor is Guid g?g:Guid.Parse(Convert.ToString(valor)!);
        if(moto.HasValue) await BloquearMoto(cn,trx,moto.Value,ct);
        string estado; DateTime inicio; int duracion; string motivo; string servicio;
        await using(var cmd=Crear(cn,trx,"SELECT estado,inicio_local,duracion_minutos,motivo,tipo_servicio FROM citas WHERE id=@id FOR UPDATE;",("@id",id.ToString("D"))))
        await using(var r=await cmd.ExecuteReaderAsync(ct))
        {
            if(!await r.ReadAsync(ct)) throw new ExcepcionValidacion("Cita inexistente.");
            estado=r.GetString(0); inicio=r.GetDateTime(1); duracion=r.GetInt32(2); motivo=r.GetString(3); servicio=r.GetString(4);
        }
        if(estado!=d.EstadoEsperado || inicio!=d.InicioEsperado) throw new ConflictoRegistroException("La cita cambio. Actualiza la agenda y vuelve a intentar.");
        if(await Escalar(cn,trx,ct,"SELECT id FROM trabajos WHERE cita_id=@id AND (estado<>'RECHAZADO' OR @accion<>'CANCELAR') LIMIT 1;",("@id",id.ToString("D")),("@accion",d.Accion)) is not null)
            throw new ConflictoRegistroException("La cita ya tiene un trabajo registrado. Resuelvelo desde la revision de taller.");
        if(d.Accion=="REPROGRAMAR" || d.Accion=="CONFIRMAR") await MySqlEtapasCita.VerificarAsync(cn,trx,moto,id,d.TipoServicio??servicio,ct);
        if(d.Accion=="REPROGRAMAR" && moto.HasValue) await VerificarHorario(cn,trx,moto.Value,id,d.InicioLocal!.Value,d.DuracionMinutos!.Value,ct);
        await Ejecutar(cn,trx,ct,"UPDATE citas SET estado=@estado,inicio_local=@inicio,duracion_minutos=@duracion,motivo=@motivo,tipo_servicio=@servicio WHERE id=@id;",("@estado",nuevo),("@inicio",d.InicioLocal??inicio),("@duracion",d.DuracionMinutos??duracion),("@motivo",d.Motivo??motivo),("@servicio",d.TipoServicio??servicio),("@id",id.ToString("D")));
        await Auditar(cn,trx,actor,"CITA_"+d.Accion,"citas",id,new { EstadoAnterior=estado,EstadoNuevo=nuevo,InicioAnterior=inicio,InicioNuevo=d.InicioLocal??inicio,DuracionAnterior=duracion,DuracionNueva=d.DuracionMinutos??duracion,TipoAnterior=servicio,TipoNuevo=d.TipoServicio??servicio },ct);
        await trx.CommitAsync(ct); return id;
    }
    private static async Task BloquearMoto(MySqlConnection cn,MySqlTransaction trx,Guid moto,CancellationToken ct)
    {
        if(await Escalar(cn,trx,ct,"""
            SELECT m.id FROM motocicletas m JOIN historial_propietarios h ON h.motocicleta_id=m.id AND h.fecha_fin IS NULL
            JOIN clientes c ON c.id=h.cliente_id AND c.activo=TRUE WHERE m.id=@moto AND m.estado='ACTIVA' FOR UPDATE;
            """,("@moto",moto.ToString("D"))) is null) throw new ExcepcionValidacion("Motocicleta no disponible.");
    }
    private static async Task VerificarHorario(MySqlConnection cn,MySqlTransaction trx,Guid moto,Guid id,DateTime inicio,int minutos,CancellationToken ct)
    {
        if(await Escalar(cn,trx,ct,"""
            SELECT id FROM citas WHERE motocicleta_id=@moto AND id<>@id AND estado IN ('PROGRAMADA','CONFIRMADA')
              AND inicio_local<@fin AND DATE_ADD(inicio_local, INTERVAL duracion_minutos MINUTE)>@inicio LIMIT 1;
            """,("@moto",moto.ToString("D")),("@id",id.ToString("D")),("@inicio",inicio),("@fin",inicio.AddMinutes(minutos))) is not null) throw new ConflictoRegistroException("La motocicleta ya tiene una cita en ese horario.");
    }
}

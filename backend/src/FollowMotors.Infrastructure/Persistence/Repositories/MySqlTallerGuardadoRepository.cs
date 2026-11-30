using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro;
using FollowMotors.Application.Features.Taller.Modelos;
using MySqlConnector;
using FollowMotors.Domain.Agenda;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlTallerGuardadoRepository(string cadenaConexion) : IGuardadoTaller
{
    private static string Id(Guid id)
    {
        return id.ToString("D");
    }
    private static async Task BloquearMoto(MySqlConnection cn,MySqlTransaction trx,Guid? moto,CancellationToken ct)
    {
        if(moto is Guid m && await Escalar(cn,trx,ct,"SELECT id FROM motocicletas WHERE id=@m AND estado='ACTIVA' FOR UPDATE;",("@m",Id(m))) is null)
            throw new ExcepcionValidacion("Motocicleta no disponible.");
    }
    private static Guid? GuidOpcional(object? valor)
    {
        if (valor is null or DBNull)
            return null;

        if (valor is Guid id)
            return id;

        return Guid.Parse(Convert.ToString(valor)!);
    }
    public async Task<Guid> CompletarAsync(Guid actor,Guid cita,CompletarTrabajoDto d,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted,ct);
        var moto=GuidOpcional(await Escalar(cn,trx,ct,"SELECT motocicleta_id FROM citas WHERE id=@id;",("@id",Id(cita))));
        await BloquearMoto(cn,trx,moto,ct);
        string estado,tipo; DateTime inicio;
        await using(var cmd=Crear(cn,trx,"SELECT estado,tipo_servicio,inicio_local FROM citas WHERE id=@id FOR UPDATE;",("@id",Id(cita))))
        await using(var r=await cmd.ExecuteReaderAsync(ct))
        {
            if(!await r.ReadAsync(ct)) throw new ExcepcionValidacion("Cita inexistente.");
            estado=r.GetString(0);tipo=r.GetString(1);inicio=r.GetDateTime(2);
        }
        if(!ReglasTrabajo.FechaTrabajoPermitida(estado,d.Fecha,DateOnly.FromDateTime(inicio))) throw new ExcepcionValidacion("La cita debe estar confirmada y la fecha de trabajo no puede preceder a la cita.");
        var etapa=await MySqlEtapasCita.VerificarAsync(cn,trx,moto,cita,tipo,ct);
        Guid? anterior=null; string? estadoAnterior=null; Guid? mecanicoAnterior=null;
        await using(var cmd=Crear(cn,trx,"SELECT id,estado,mecanico_id FROM trabajos WHERE cita_id=@id FOR UPDATE;",("@id",Id(cita))))
        await using(var r=await cmd.ExecuteReaderAsync(ct))
            if(await r.ReadAsync(ct)){anterior=r.GetGuid(0);estadoAnterior=r.GetString(1);mecanicoAnterior=r.GetGuid(2);}
        if(!ReglasTrabajo.PuedeEnviar(estado,estadoAnterior,mecanicoAnterior,actor)) throw new ConflictoRegistroException("El trabajo ya fue enviado o pertenece a otro tecnico.");
        var trabajo=Guid.NewGuid();
        // Cada envio conserva una instantanea auditable. El rechazo libera la cita para el mismo tecnico.
        if(anterior is Guid previo)
        {
            trabajo=previo;
            await Ejecutar(cn,trx,ct,"""
                UPDATE trabajos SET fecha_realizacion=@fecha,kilometraje_informativo=@km,descripcion=@desc,evidencia_foto=@foto,estado='PENDIENTE',validador_id=NULL,fecha_validacion_utc=NULL,dentro_plazo=NULL,observaciones=NULL WHERE id=@id;
                """,("@fecha",d.Fecha.ToDateTime(TimeOnly.MinValue)),("@km",d.Kilometraje),("@desc",d.Descripcion),("@foto",d.EvidenciaFoto),("@id",Id(trabajo)));
        }
        else await Ejecutar(cn,trx,ct,"""
            INSERT INTO trabajos(id,motocicleta_id,cita_id,tipo,etapa_id,mecanico_id,fecha_realizacion,kilometraje_informativo,descripcion,evidencia_foto,estado)
            VALUES(@id,@moto,@cita,@tipo,@etapa,@actor,@fecha,@km,@desc,@foto,'PENDIENTE');
            """,("@id",Id(trabajo)),("@moto",moto?.ToString("D")),("@cita",Id(cita)),("@tipo",etapa.HasValue?"GARANTIA":"OTRO"),("@etapa",etapa),("@actor",Id(actor)),("@fecha",d.Fecha.ToDateTime(TimeOnly.MinValue)),("@km",d.Kilometraje),("@desc",d.Descripcion),("@foto",d.EvidenciaFoto));
        await Auditar(cn,trx,actor,anterior.HasValue?"TRABAJO_REENVIADO":"TRABAJO_ENVIADO","trabajos",trabajo,new { Cita=cita,Etapa=etapa,d.Fecha,d.Kilometraje,d.Descripcion,Evidencia=d.EvidenciaFoto is not null },ct);
        await trx.CommitAsync(ct);return trabajo;
    }
    public async Task<Guid> ValidarAsync(Guid actor,Guid trabajo,ValidarTrabajoDto d,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted,ct);
        var moto=GuidOpcional(await Escalar(cn,trx,ct,"SELECT motocicleta_id FROM trabajos WHERE id=@id;",("@id",Id(trabajo))));
        await BloquearMoto(cn,trx,moto,ct);
        var cita=GuidOpcional(await Escalar(cn,trx,ct,"SELECT cita_id FROM trabajos WHERE id=@id;",("@id",Id(trabajo)))) ?? throw new ExcepcionValidacion("Trabajo de cita inexistente.");
        string estadoCita=Convert.ToString(await Escalar(cn,trx,ct,"SELECT estado FROM citas WHERE id=@id FOR UPDATE;",("@id",Id(cita))))??"";
        string estado; string tipo; int dias; Guid mecanico; ulong? etapa;
        await using(var cmd=Crear(cn,trx,"""
            SELECT t.estado,a.tipo_servicio,COALESCE(GREATEST(DATEDIFF(t.fecha_realizacion,DATE_ADD(m.fecha_compra,INTERVAL e.meses_desde_compra MONTH)),0),0),t.mecanico_id,t.etapa_id,t.fecha_realizacion,t.kilometraje_informativo,t.descripcion,SHA2(t.evidencia_foto,256)
            FROM trabajos t JOIN citas a ON a.id=t.cita_id LEFT JOIN motocicletas m ON m.id=t.motocicleta_id LEFT JOIN etapas_mantenimiento e ON e.id=t.etapa_id WHERE t.id=@id FOR UPDATE;
            """,("@id",Id(trabajo))))
        await using(var r=await cmd.ExecuteReaderAsync(ct))
        {
            if(!await r.ReadAsync(ct))throw new ExcepcionValidacion("Trabajo inexistente.");
            estado=r.GetString(0);tipo=r.GetString(1);dias=r.GetInt32(2);mecanico=r.GetGuid(3);etapa=r.IsDBNull(4)?null:r.GetUInt64(4);
            if(DateOnly.FromDateTime(r.GetDateTime(5))!=d.FechaEsperada || r.GetUInt32(6)!=d.KilometrajeEsperado || r.GetString(7)!=d.DescripcionEsperada || Texto(r,8)!=d.EvidenciaHashEsperada)
                throw new ConflictoRegistroException("El mecanico modifico el trabajo. Actualiza y revisa de nuevo.");
        }
        if(estado!="PENDIENTE" || estadoCita!="CONFIRMADA")throw new ConflictoRegistroException("El trabajo ya fue resuelto o la cita no esta confirmada.");
        if(!ReglasTrabajo.PuedeValidar(estadoCita,estado,mecanico,actor))throw new ExcepcionValidacion("El tecnico no puede aprobar su propio trabajo.");
        if(ReglasTrabajo.RequiereJustificacion(d.Aprobar,dias) && string.IsNullOrWhiteSpace(d.Observaciones))throw new ExcepcionValidacion("Indica el motivo de devolucion o justifica la tolerancia del atraso.");
        if(d.Aprobar)
        {
            var vigente=await MySqlEtapasCita.VerificarAsync(cn,trx,moto,cita,tipo,ct);
            if(vigente!=etapa)throw new ConflictoRegistroException("La etapa del trabajo ya no coincide con la cita.");
            if(etapa.HasValue && dias>0)
            {
                await Ejecutar(cn,trx,ct,"""
                    INSERT INTO resoluciones_atraso(id,trabajo_id,dias_atraso,decision,motivo,resuelta_por) VALUES(@id,@t,@dias,'ACEPTAR',@motivo,@actor);
                    """,("@id",Id(Guid.NewGuid())),("@t",Id(trabajo)),("@dias",dias),("@motivo",d.Observaciones!.Trim()),("@actor",Id(actor)));
            }
        }
        await Ejecutar(cn,trx,ct,"""
            UPDATE trabajos SET estado=@estado,validador_id=@actor,fecha_validacion_utc=UTC_TIMESTAMP(6),dentro_plazo=@plazo,observaciones=@obs WHERE id=@id;
            """,("@estado",d.Aprobar?"APROBADO":"RECHAZADO"),("@actor",Id(actor)),("@plazo",d.Aprobar&&etapa.HasValue?(bool?)(dias==0):null),("@obs",d.Observaciones?.Trim()),("@id",Id(trabajo)));
        if(d.Aprobar)await Ejecutar(cn,trx,ct,"UPDATE citas SET estado='REALIZADA' WHERE id=@id;",("@id",Id(cita)));
        await Auditar(cn,trx,actor,d.Aprobar?"TRABAJO_APROBADO":"TRABAJO_RECHAZADO","trabajos",trabajo,new { Cita=cita,d.Aprobar,d.Observaciones,DiasAtraso=dias },ct);
        await trx.CommitAsync(ct);return trabajo;
    }
    public async Task<Guid> EntregarAsync(Guid actor,Guid trabajo,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(ct);
        var cita=GuidOpcional(await Escalar(cn,trx,ct,"SELECT cita_id FROM trabajos WHERE id=@id;",("@id",Id(trabajo)))) ?? throw new ExcepcionValidacion("Trabajo de cita inexistente.");
        var estadoCita=Convert.ToString(await Escalar(cn,trx,ct,"SELECT estado FROM citas WHERE id=@id FOR UPDATE;",("@id",Id(cita))))??"";
        await using(var cmd=Crear(cn,trx,"SELECT estado,mecanico_id,entregada_utc FROM trabajos WHERE id=@id FOR UPDATE;",("@id",Id(trabajo))))
        await using(var r=await cmd.ExecuteReaderAsync(ct))
            if(!await r.ReadAsync(ct)||!ReglasTrabajo.PuedeEntregar(estadoCita,r.GetString(0),r.GetGuid(1),actor,!r.IsDBNull(2)))
                throw new ConflictoRegistroException("Solo el tecnico responsable puede entregar un trabajo aprobado y no entregado.");
        await Ejecutar(cn,trx,ct,"UPDATE trabajos SET entregada_utc=UTC_TIMESTAMP(6),entregada_por=@actor WHERE id=@id;",("@actor",Id(actor)),("@id",Id(trabajo)));
        await Auditar(cn,trx,actor,"MOTOCICLETA_ENTREGADA","trabajos",trabajo,new { Cita=cita },ct);
        await trx.CommitAsync(ct);return trabajo;
    }
}

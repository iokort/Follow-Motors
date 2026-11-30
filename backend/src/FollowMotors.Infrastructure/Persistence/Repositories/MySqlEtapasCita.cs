using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro;
using FollowMotors.Domain.Agenda;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
internal static class MySqlEtapasCita
{
    internal static async Task<ulong?> VerificarAsync(MySqlConnection cn,MySqlTransaction trx,Guid? moto,Guid cita,string tipo,CancellationToken ct)
    {
        if(ReglasCita.NumeroEtapa(tipo) is not int numero) return null;
        if(moto is null) throw new ExcepcionValidacion("Los servicios de garantia requieren una CFMOTO registrada.");
        var id=moto.Value.ToString("D");
        var etapa=await Escalar(cn,trx,ct,"""
            SELECT e.id FROM motocicletas m JOIN garantias g ON g.motocicleta_id=m.id AND g.estado='VIGENTE'
            JOIN etapas_mantenimiento e ON e.plan_id=m.plan_id
            WHERE m.id=@moto AND m.estado='ACTIVA' AND e.numero_etapa=@numero
              AND NOT EXISTS (SELECT 1 FROM trabajos t WHERE t.motocicleta_id=m.id AND t.etapa_id=e.id AND t.estado='APROBADO')
              AND NOT EXISTS (SELECT 1 FROM etapas_mantenimiento anterior WHERE anterior.plan_id=m.plan_id AND anterior.numero_etapa<e.numero_etapa
                AND NOT EXISTS (SELECT 1 FROM trabajos t WHERE t.motocicleta_id=m.id AND t.etapa_id=anterior.id AND t.estado='APROBADO'));
            """,("@moto",id),("@numero",numero));
        if(etapa is null) throw new ExcepcionValidacion("Selecciona el siguiente servicio pendiente de una garantia vigente. Los anteriores deben estar aprobados.");
        if(await Escalar(cn,trx,ct,"SELECT id FROM citas WHERE motocicleta_id=@moto AND tipo_servicio=@tipo AND estado IN ('PROGRAMADA','CONFIRMADA') AND id<>@cita LIMIT 1;",("@moto",id),("@tipo",tipo),("@cita",cita.ToString("D"))) is not null)
            throw new ConflictoRegistroException("Ya existe una cita abierta para esta etapa.");
        return Convert.ToUInt64(etapa);
    }
}

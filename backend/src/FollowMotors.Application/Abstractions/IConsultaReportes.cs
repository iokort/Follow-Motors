using FollowMotors.Application.Features.Reportes.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IConsultaReportes
{
    Task<ReporteDto> ObtenerAsync(DateOnly desde,DateOnly hasta,Guid? mecanico,CancellationToken ct);
}

using MediatR;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Reportes.Modelos;
namespace FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte;
public sealed class ObtenerReporteHandler(IConsultaReportes repositorio) : IRequestHandler<ObtenerReporteQuery, ReporteDto>
{
    public Task<ReporteDto> Handle(ObtenerReporteQuery solicitud, CancellationToken ct)
    {
        return repositorio.ObtenerAsync(solicitud.Desde, solicitud.Hasta, solicitud.Mecanico, ct);
    }
}

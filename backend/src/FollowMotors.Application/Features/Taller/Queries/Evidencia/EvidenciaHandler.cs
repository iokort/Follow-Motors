using MediatR;
using FollowMotors.Application.Abstractions;
namespace FollowMotors.Application.Features.Taller.Queries.Evidencia;
public sealed class EvidenciaHandler(IConsultaEvidencia repositorio) : IRequestHandler<EvidenciaQuery, EvidenciaDto>
{
    public async Task<EvidenciaDto> Handle(EvidenciaQuery solicitud, CancellationToken ct)
    {
        var evidencia = await repositorio.ObtenerAsync(solicitud.TrabajoId, solicitud.TecnicoId, ct);
        return new EvidenciaDto(evidencia);
    }
}

using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Queries.ObtenerDirectorio;
public sealed class ObtenerTecnicosHandler(IConsultaDirectorio consultas) : IRequestHandler<ObtenerTecnicosQuery, IReadOnlyList<TecnicoDto>>
{
    public Task<IReadOnlyList<TecnicoDto>> Handle(ObtenerTecnicosQuery solicitud, CancellationToken ct)
    {
        return consultas.TecnicosAsync(ct);
    }
}

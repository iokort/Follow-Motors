using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Queries.ObtenerCatalogo;
public sealed class ObtenerCatalogoHandler(IConsultaRegistro consultas)
    : IRequestHandler<ObtenerCatalogoQuery, CatalogoRegistroDto>
{
    public Task<CatalogoRegistroDto> Handle(ObtenerCatalogoQuery consulta,
        CancellationToken ct)
    {
        return consultas.ObtenerCatalogoAsync(ct);
    }
}

using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Queries.ObtenerCatalogo;
public sealed record ObtenerCatalogoQuery : IRequest<CatalogoRegistroDto>;

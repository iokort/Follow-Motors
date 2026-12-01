using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Queries.ObtenerDirectorio;
public sealed record ObtenerTecnicosQuery : IRequest<IReadOnlyList<TecnicoDto>>;

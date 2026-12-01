using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Queries.ObtenerDirectorio;
public sealed record ObtenerDirectorioQuery : IRequest<IReadOnlyList<FichaClienteDto>>;

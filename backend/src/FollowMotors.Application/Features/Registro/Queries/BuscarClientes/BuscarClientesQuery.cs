using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Queries.BuscarClientes;
public sealed record BuscarClientesQuery(string Termino) : IRequest<IReadOnlyList<ClienteEncontradoDto>>;

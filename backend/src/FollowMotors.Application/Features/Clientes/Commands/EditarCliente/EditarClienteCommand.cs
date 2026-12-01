using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
public sealed record EditarClienteCommand(Guid ActorId, Guid ClienteId, EditarClienteDto Datos) : IRequest<Guid>;

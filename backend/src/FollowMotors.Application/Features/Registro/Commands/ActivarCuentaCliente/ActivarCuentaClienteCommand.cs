using MediatR;
namespace FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;

public sealed record ActivarCuentaClienteCommand(Guid ActorId, Guid ClienteId, string Correo, string Contrasena)
    : IRequest<Guid>;

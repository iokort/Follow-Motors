using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.RegistrarServicioTaller;
public sealed record RegistrarServicioTallerCommand(Guid ActorId, Guid ClienteId, Guid MotoId, ServicioTallerDto Datos) : IRequest<Guid>;

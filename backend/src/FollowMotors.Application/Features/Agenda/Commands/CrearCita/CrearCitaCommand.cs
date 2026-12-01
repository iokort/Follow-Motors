using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Commands.CrearCita;
public sealed record CrearCitaCommand(Guid ActorId,NuevaCitaDto Datos) : IRequest<Guid>;

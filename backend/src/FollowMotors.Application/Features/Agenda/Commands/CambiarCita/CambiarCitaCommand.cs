using FollowMotors.Application.Features.Agenda.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
public sealed record CambiarCitaCommand(Guid ActorId,Guid CitaId,CambiarCitaDto Datos) : IRequest<Guid>;

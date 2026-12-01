using MediatR;
namespace FollowMotors.Application.Features.Taller.Queries.Evidencia;
public sealed record EvidenciaQuery(Guid TrabajoId,Guid? TecnicoId):IRequest<EvidenciaDto>;
public sealed record EvidenciaDto(string? Foto);

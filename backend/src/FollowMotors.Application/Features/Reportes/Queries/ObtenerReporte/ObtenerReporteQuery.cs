using MediatR;
using FollowMotors.Application.Features.Reportes.Modelos;
namespace FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte;
// El actor se obtiene de la sesion, nunca de un parametro del cliente HTTP.
public sealed record ObtenerReporteQuery(DateOnly Desde,DateOnly Hasta,Guid? Mecanico):IRequest<ReporteDto>;

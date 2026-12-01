using MediatR;

namespace FollowMotors.Application.Common.Validacion;

// El pipeline valida ANTES de invocar cada Handler.
public sealed class ComportamientoValidacion<TSolicitud, TRespuesta>(
    IEnumerable<IValidador<TSolicitud>> validadores)
    : IPipelineBehavior<TSolicitud, TRespuesta>
    where TSolicitud : notnull
{
    public async Task<TRespuesta> Handle(
        TSolicitud solicitud,
        RequestHandlerDelegate<TRespuesta> siguiente,
        CancellationToken cancellationToken)
    {
        foreach (var validador in validadores)
            validador.Validar(solicitud);

        return await siguiente();
    }
}

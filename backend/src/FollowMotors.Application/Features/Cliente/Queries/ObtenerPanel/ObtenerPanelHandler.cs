using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common;
using MediatR;
namespace FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;

public sealed class ObtenerPanelHandler(IConsultaPanelCliente consultas, TimeProvider reloj)
    : IRequestHandler<ObtenerPanelQuery, PanelClienteDto>
{
    public async Task<PanelClienteDto> Handle(ObtenerPanelQuery solicitud, CancellationToken ct)
    {
        var datos = await consultas.ObtenerAsync(solicitud.UsuarioId, ct);
        var hoy = FechaAgencia.Hoy(reloj.GetUtcNow());
        var motos = new List<MotoClienteDto>();
        foreach (var moto in datos.Motos)
        {
            motos.Add(SeguimientoMotocicleta.PrepararMoto(moto, hoy));
        }

        return new PanelClienteDto(datos.Perfil, motos.ToArray());
    }

}

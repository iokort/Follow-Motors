using FollowMotors.Application.Abstractions;
using FollowMotors.Domain.Registro;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
public sealed class EditarMotoHandler(IGuardadoClientes guardado) : IRequestHandler<EditarMotoCommand, Guid>
{
    public Task<Guid> Handle(EditarMotoCommand solicitud, CancellationToken ct)
    {
        var datos = solicitud.Datos with
        {
            Vin = ReglasMotocicleta.NormalizarVin(solicitud.Datos.Vin)
        };

        return guardado.EditarMotoAsync(solicitud.ActorId, solicitud.ClienteId, solicitud.MotoId, datos, ct);
    }
}

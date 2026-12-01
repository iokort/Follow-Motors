using FollowMotors.Application.Features.Clientes.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IGuardadoClientes
{
    Task<Guid> EditarClienteAsync(Guid actor, Guid id, EditarClienteDto datos, CancellationToken ct);
    Task<Guid> EditarMotoAsync(Guid actor, Guid cliente, Guid id, EditarMotoDto datos, CancellationToken ct);
    Task<Guid> RegistrarServicioAsync(Guid actor, Guid cliente, Guid moto, ServicioTallerDto datos, CancellationToken ct);
}

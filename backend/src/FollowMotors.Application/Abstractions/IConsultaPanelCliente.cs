using FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;
namespace FollowMotors.Application.Abstractions;

public interface IConsultaPanelCliente
{
    Task<DatosPanelClienteDto> ObtenerAsync(Guid usuarioId, CancellationToken ct);
}

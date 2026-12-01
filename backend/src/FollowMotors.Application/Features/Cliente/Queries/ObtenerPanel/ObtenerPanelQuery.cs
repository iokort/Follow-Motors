using MediatR;
namespace FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;

public sealed record ObtenerPanelQuery(Guid UsuarioId) : IRequest<PanelClienteDto>;

using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Queries.BuscarClientes;
public sealed class BuscarClientesHandler(IConsultaRegistro consultas)
    : IRequestHandler<BuscarClientesQuery, IReadOnlyList<ClienteEncontradoDto>>
{
    public Task<IReadOnlyList<ClienteEncontradoDto>> Handle(BuscarClientesQuery consulta,
        CancellationToken ct)
    {
        return consultas.BuscarClientesAsync(consulta.Termino.Trim(), ct);
    }
}

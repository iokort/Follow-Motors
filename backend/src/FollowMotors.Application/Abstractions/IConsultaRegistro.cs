using FollowMotors.Application.Features.Registro.Modelos;
namespace FollowMotors.Application.Abstractions;

public interface IConsultaRegistro
{
    Task<IReadOnlyList<ClienteEncontradoDto>> BuscarClientesAsync(string termino, CancellationToken ct);
    Task<ClienteEncontradoDto?> BuscarPorIdAsync(Guid clienteId, CancellationToken ct);
    Task<CatalogoRegistroDto> ObtenerCatalogoAsync(CancellationToken ct);
    Task<bool> ExisteVinAsync(string vin, CancellationToken ct);
    Task<bool> ExisteCuentaAsync(string correo, CancellationToken ct);
}

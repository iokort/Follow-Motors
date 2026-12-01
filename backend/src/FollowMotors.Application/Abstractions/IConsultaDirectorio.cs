using FollowMotors.Application.Features.Clientes.Modelos;
namespace FollowMotors.Application.Abstractions;
public interface IConsultaDirectorio
{
    Task<DatosDirectorioDto> ObtenerAsync(CancellationToken ct);
    Task<IReadOnlyList<TecnicoDto>> TecnicosAsync(CancellationToken ct);
}

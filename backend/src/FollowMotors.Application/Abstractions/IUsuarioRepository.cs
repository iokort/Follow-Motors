using FollowMotors.Domain.Entities;

namespace FollowMotors.Application.Abstractions;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken);
    Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task CrearPrimerDirectorAsync(string nombre,string correo,string hashContrasena,CancellationToken ct);
    Task CrearPrimerGerenteAsync(string nombre, string correo, string hashContrasena,
        CancellationToken cancellationToken);
}

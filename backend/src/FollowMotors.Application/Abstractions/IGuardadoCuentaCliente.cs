namespace FollowMotors.Application.Abstractions;

public interface IGuardadoCuentaCliente
{
    Task<Guid> ActivarAsync(Guid actorId, Guid clienteId, string correo, string hash, CancellationToken ct);
}

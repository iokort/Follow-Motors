namespace FollowMotors.Application.Abstractions;
public interface IGuardadoMecanico
{
    Task<Guid> CrearMecanicoAsync(Guid actor, string nombre, string correo, string hash, CancellationToken ct);
}

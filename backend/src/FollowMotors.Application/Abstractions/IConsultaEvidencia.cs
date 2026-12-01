namespace FollowMotors.Application.Abstractions;
public interface IConsultaEvidencia
{
    Task<string?> ObtenerAsync(Guid trabajo, Guid? tecnico, CancellationToken ct);
}

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed record ResultadoLogin(
    Guid Id,
    string Nombre,
    string Correo,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permisos);

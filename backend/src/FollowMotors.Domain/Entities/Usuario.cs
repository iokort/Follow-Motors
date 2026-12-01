namespace FollowMotors.Domain.Entities;

// Identidad de negocio sin dependencias de HTTP ni de MySQL.
public sealed record Usuario(
    Guid Id,
    string Nombre,
    string Correo,
    string HashContrasena,
    bool Activo,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permisos);

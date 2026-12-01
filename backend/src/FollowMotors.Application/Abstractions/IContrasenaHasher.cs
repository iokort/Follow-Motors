namespace FollowMotors.Application.Abstractions;

public interface IContrasenaHasher
{
    string GenerarHash(string contrasena);
    bool Verificar(string contrasena, string hashAlmacenado);
}

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed class CredencialesInvalidasException()
    : Exception("Correo o contraseña incorrectos.");

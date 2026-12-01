using MediatR;

namespace FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;

public sealed record IniciarSesionCommand(string Correo, string Contrasena)
    : IRequest<ResultadoLogin>;

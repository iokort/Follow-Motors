using MediatR;

namespace FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;

// Solo lo invoca la consola durante la puesta en marcha; no se expone en HTTP.
public sealed record CrearGerenteInicialCommand(string Nombre, string Correo, string Contrasena, string Rol = "GERENTE")
    : IRequest;

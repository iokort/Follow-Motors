using FollowMotors.Application.Features.Registro.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;

public sealed record RegistrarClienteMotoCommand(
    Guid ActorId, bool PuedeCrearCuenta, Guid? ClienteExistenteId,
    DatosClienteNuevo? ClienteNuevo, DatosMotocicleta Moto, string? ContrasenaNueva)
    : IRequest<RegistroConfirmadoDto>;

using FollowMotors.Application.Features.Registro.Modelos;
namespace FollowMotors.Api.Registro;

// JSON solo con datos del formulario: el usuario actor se obtiene de la cookie.
public sealed record SolicitudRegistroDto(Guid? ClienteExistenteId,
    DatosClienteNuevo? ClienteNuevo, DatosMotocicleta Moto, string? ContrasenaNueva);

public sealed record SolicitudActivarCuentaDto(string Correo, string Contrasena);

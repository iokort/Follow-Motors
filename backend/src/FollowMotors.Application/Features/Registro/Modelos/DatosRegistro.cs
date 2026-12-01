namespace FollowMotors.Application.Features.Registro.Modelos;

public sealed record DatosClienteNuevo(string Nombre, string Apellidos, string Telefono,
    string Correo);
public sealed record DatosMotocicleta(string Vin, DateOnly FechaCompra, ulong ModeloId,
    ulong? VarianteId, ulong PlanId, string Origen, string? AgenciaOrigen, bool SoloTaller = false);

// DTO exclusivo de persistencia, con valores validados por Application.
// La contrasena ya transformada en hash nunca vuelve a enviarse al navegador.
public sealed record DatosParaGuardar(
    Guid ActorId, Guid ClienteId, Guid MotoId, Guid? UsuarioNuevoId,
    Guid? ClienteExistenteId, string? NombreCliente, string? TelefonoCliente,
    string? CorreoCliente, string? HashContrasena,
    string Vin, DateOnly FechaCompra, ulong ModeloId, ulong? VarianteId,
    ulong PlanId, string Origen, string? AgenciaOrigen, string EstadoGarantia);

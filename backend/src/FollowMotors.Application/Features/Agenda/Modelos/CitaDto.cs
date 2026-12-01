namespace FollowMotors.Application.Features.Agenda.Modelos;
public sealed record NuevaCitaDto(Guid? MotocicletaId, string? MarcaExterna, string? ModeloExterno, string? ContactoExterno, string? TelefonoExterno, DateTime InicioLocal, int DuracionMinutos, string Motivo, string TipoServicio);
public sealed record CitaDto(Guid Id, Guid? MotocicletaId, string? Vin, string Cliente, string? Telefono, string Marca, string Modelo, DateTime InicioLocal, int DuracionMinutos, string Motivo, string Estado, string TipoServicio, int PuntosCarga, FollowMotors.Application.Features.Taller.Modelos.TrabajoDto? Trabajo = null);
public sealed record CambiarCitaDto(string Accion, string EstadoEsperado, DateTime InicioEsperado, DateTime? InicioLocal, int? DuracionMinutos, string? Motivo, string? TipoServicio);
public sealed record UnidadAgendaDto(Guid Id, string Vin, string Modelo, string Cliente, long NumeroCliente, string? Telefono, int? ProximaEtapa = null, bool EtapaAgendada = false);

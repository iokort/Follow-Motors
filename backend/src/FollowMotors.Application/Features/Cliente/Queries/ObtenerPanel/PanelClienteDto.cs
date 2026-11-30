namespace FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;

public sealed record PerfilClienteDto(long NumeroCliente, string Nombre);
public sealed record EtapaMotoDto(ulong Id, int Numero, int Meses, int DiasAviso, string Nombre);
public sealed record HistorialServicioDto(Guid Id, ulong? EtapaId, string Nombre, DateOnly Fecha, uint Kilometraje, string? Descripcion = null, DateTime? EntregadaUtc = null);
public sealed record CitaServicioDto(int Numero, DateTime InicioLocal, string Estado);
public sealed record MotoConsultadaDto(Guid Id, string Vin, string Modelo, string CodigoModelo,
    string? Variante, string? CodigoVariante, DateOnly FechaCompra, string Origen,
    string? AgenciaOrigen, string EstadoGarantia, List<EtapaMotoDto> Etapas, List<HistorialServicioDto> Historial, List<CitaServicioDto> Citas);
public sealed record DatosPanelClienteDto(PerfilClienteDto? Perfil, IReadOnlyList<MotoConsultadaDto> Motos);

public sealed record ServicioClienteDto(int Numero, string Nombre, DateOnly FechaRecomendada,
    string Estado, int DiasRestantes, DateOnly? FechaRealizada, uint? Kilometraje, DateTime? FechaCita = null, string? EstadoCita = null, string? EstadoPlazo = null);
public sealed record MotoClienteDto(Guid Id, string Vin, string Modelo, string CodigoModelo,
    string? Variante, string? CodigoVariante, DateOnly FechaCompra, string Origen,
    string? AgenciaOrigen, string EstadoGarantia, IReadOnlyList<ServicioClienteDto> Servicios,
    ServicioClienteDto? ProximoServicio, IReadOnlyList<HistorialServicioDto> Historial);
public sealed record PanelClienteDto(PerfilClienteDto? Perfil, IReadOnlyList<MotoClienteDto> Motos);

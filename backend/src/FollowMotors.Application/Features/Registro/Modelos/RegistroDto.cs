namespace FollowMotors.Application.Features.Registro.Modelos;

public sealed record ClienteEncontradoDto(Guid Id, long NumeroCliente, string Nombre,
    string? Correo, string? Telefono, int TotalMotos, bool TieneCuenta = false);
public sealed record VarianteDto(ulong Id, string Codigo, string Nombre);
public sealed record ModeloDto(ulong Id, string Codigo, string Nombre,
    IReadOnlyList<VarianteDto> Variantes);
public sealed record EtapaDto(int NumeroEtapa, int MesesDesdeCompra, string Nombre);
public sealed record PlanDto(ulong Id, string Codigo, string Nombre,
    IReadOnlyList<EtapaDto> Etapas);
public sealed record CatalogoRegistroDto(IReadOnlyList<ModeloDto> Modelos,
    IReadOnlyList<PlanDto> Planes);
public sealed record RegistroConfirmadoDto(Guid ClienteId, long NumeroCliente,
    Guid MotocicletaId, string Vin, string EstadoGarantia, bool CuentaCreada);

namespace FollowMotors.Application.Features.Taller.Modelos;
public sealed record TrabajoDto(Guid Id, string Estado, string Mecanico, DateOnly Fecha, uint Kilometraje,
    string Descripcion, string? Observaciones, int DiasAtraso, Guid MecanicoId, string? EvidenciaHash = null, DateTime? EntregadaUtc = null);
public sealed record CompletarTrabajoDto(DateOnly Fecha, uint Kilometraje, string Descripcion, string? EvidenciaFoto = null);
public sealed record ValidarTrabajoDto(bool Aprobar, string? Observaciones, DateOnly FechaEsperada, uint KilometrajeEsperado, string DescripcionEsperada, string? EvidenciaHashEsperada = null);
public sealed record CrearMecanicoDto(string Nombre, string Correo, string Contrasena);

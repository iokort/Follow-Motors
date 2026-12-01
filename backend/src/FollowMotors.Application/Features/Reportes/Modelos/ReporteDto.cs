namespace FollowMotors.Application.Features.Reportes.Modelos;
public sealed record ActividadTrabajoDto(Guid Id, Guid MecanicoId,string Mecanico,DateOnly Fecha,string Tipo,string Modelo,string Estado,bool Entregada);
public sealed record ModeloReporteDto(string Modelo,long Registradas,long Activas,long AltasPeriodo);
public sealed record ConteoReporteDto(string Nombre,long Total);
public sealed record PerfilReporteDto(Guid Id,string Nombre,string Rol,long AltasClientes,long AltasMotos,long CitasCreadas,long Aprobaciones,long Devoluciones,long MotosActuales,long TrabajosPeriodo,long CitasPeriodo);
public sealed record ReporteDto(IReadOnlyList<ActividadTrabajoDto> Actividad,IReadOnlyList<ModeloReporteDto> Modelos,IReadOnlyList<ConteoReporteDto> Citas,IReadOnlyList<ConteoReporteDto> Garantias,IReadOnlyList<PerfilReporteDto> Perfiles,long ClientesActivos,long ClientesNuevos);

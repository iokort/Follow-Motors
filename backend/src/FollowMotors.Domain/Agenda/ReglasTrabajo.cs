namespace FollowMotors.Domain.Agenda;
// Reglas puras del ciclo de trabajo. La transaccion y los bloqueos pertenecen a Infrastructure.
public static class ReglasTrabajo
{
    public static bool FechaTrabajoPermitida(string estadoCita, DateOnly fecha, DateOnly fechaCita) =>
        estadoCita == "CONFIRMADA" && fecha >= fechaCita;

    public static bool PuedeEnviar(string estadoCita, string? estadoTrabajo, Guid? tecnicoAnterior, Guid tecnico) =>
        estadoCita == "CONFIRMADA" && (estadoTrabajo is null || (estadoTrabajo == "RECHAZADO" && tecnicoAnterior == tecnico));
    public static bool PuedeValidar(string estadoCita, string estadoTrabajo, Guid tecnico, Guid gerente) =>
        estadoCita == "CONFIRMADA" && estadoTrabajo == "PENDIENTE" && tecnico != gerente;
    public static bool PuedeEntregar(string estadoCita,string estadoTrabajo,Guid tecnico,Guid actor,bool entregada) =>
        estadoCita == "REALIZADA" && estadoTrabajo == "APROBADO" && tecnico == actor && !entregada;
    public static bool RequiereJustificacion(bool aprobar, int diasAtraso) => !aprobar || diasAtraso > 0;
    public static string EstadoSeguimiento(string estadoPlazo, string? estadoCita, bool realizado) =>
        realizado ? "REALIZADO" : estadoCita switch
        { "PENDIENTE" => "PENDIENTE_VALIDACION", "RECHAZADO" => "REQUIERE_CORRECCION", "PROGRAMADA" or "CONFIRMADA" => "AGENDADO", _ => estadoPlazo };
}

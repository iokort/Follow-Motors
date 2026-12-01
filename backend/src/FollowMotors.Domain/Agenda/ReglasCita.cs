namespace FollowMotors.Domain.Agenda;
public static class ReglasCita
{
    public static bool TipoValido(string? tipo) => tipo is "PRIMER_SERVICIO" or "SEGUNDO_SERVICIO" or "TERCER_SERVICIO" or "MANTENIMIENTO" or "REPARACION" or "CONSULTA" or "GENERAL";
    public static int PuntosCarga(string tipo) => tipo switch
    {
        "SEGUNDO_SERVICIO" => 2,
        "TERCER_SERVICIO" => 3,
        _ => 1
    };
    public static int? NumeroEtapa(string? tipo) => tipo switch
    { "PRIMER_SERVICIO" => 1, "SEGUNDO_SERVICIO" => 2, "TERCER_SERVICIO" => 3, _ => null };
    public static bool EsAbierta(string estado) => estado is "PROGRAMADA" or "CONFIRMADA";
    public static bool PermiteCambio(string estado, string nuevo) => EsAbierta(estado) && (nuevo switch
    {
        "CONFIRMADA" => estado == "PROGRAMADA",
        "CANCELADA" => true,
        "PROGRAMADA" => true, // Reprogramacion vuelve a pendiente de confirmacion.
        _ => false
    });
    public static bool SeTraslapan(DateTime a, int minutosA, DateTime b, int minutosB) => a < b.AddMinutes(minutosB) && b < a.AddMinutes(minutosA);
}

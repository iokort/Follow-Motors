namespace FollowMotors.Application.Common;

// Una sola zona de negocio para fechas locales, vencimientos y reportes.
public static class FechaAgencia
{
    public static TimeZoneInfo Zona => TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
    public static DateTime HoraLocal(DateTimeOffset instante) => TimeZoneInfo.ConvertTime(instante, Zona).DateTime;
    public static DateOnly Hoy(DateTimeOffset instante) => DateOnly.FromDateTime(HoraLocal(instante));
    public static DateOnly Hoy() => Hoy(DateTimeOffset.UtcNow);
}

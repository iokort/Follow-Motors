namespace FollowMotors.Domain.Registro;
public static class ReglasEdicionMoto
{
    public static bool CambiaIdentidad(DateOnly fechaAnterior, ulong modeloAnterior, ulong? varianteAnterior, DateOnly fechaNueva, ulong modeloNuevo, ulong? varianteNueva)
        => fechaAnterior != fechaNueva || modeloAnterior != modeloNuevo || varianteAnterior != varianteNueva;
    public static bool FechaServicioPermitida(DateOnly servicio, DateOnly compra) => servicio >= compra;
}

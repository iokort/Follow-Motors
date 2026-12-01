namespace FollowMotors.Domain.Registro;

// Invariantes de la motocicleta; no conoce HTTP ni MySQL.
public static class ReglasMotocicleta
{
    public static string NormalizarVin(string vin) => vin.Trim().ToUpperInvariant();

    public static string EstadoGarantiaInicial(string origen) => origen switch
    {
        "PRINCIPAL" => "VIGENTE",
        "OTRA_AGENCIA" => "PENDIENTE_REVISION",
        _ => throw new ArgumentException("Origen de motocicleta desconocido.")
    };

    // Un atraso no invalida automaticamente la garantia; solo indica el plazo de servicio.
    public static string EstadoSeguimiento(bool realizado, int diasRestantes, int diasAviso) =>
        realizado ? "REALIZADO" : diasRestantes < 0 ? "ATRASADO" :
        diasRestantes <= diasAviso ? "PROXIMO" : "PROGRAMADO";

    public static DateOnly FechaVencimiento(DateOnly compra, int meses)
    {
        if (meses <= 0) throw new ArgumentOutOfRangeException(nameof(meses));
        return compra.AddMonths(meses);
    }
}

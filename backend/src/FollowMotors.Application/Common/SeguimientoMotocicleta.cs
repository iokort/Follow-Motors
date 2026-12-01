using FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;
using FollowMotors.Domain.Registro;
using FollowMotors.Domain.Agenda;

namespace FollowMotors.Application.Common;

// Proyección común para gerente y cliente. No consulta la base ni conoce HTTP.
internal static class SeguimientoMotocicleta
{
    internal static MotoClienteDto PrepararMoto(MotoConsultadaDto moto, DateOnly hoy)
    {
        var servicios = (moto.EstadoGarantia == "SIN_REGISTRO" ? Enumerable.Empty<EtapaMotoDto>() : moto.Etapas).OrderBy(e => e.Numero).Select(e => PrepararServicio(moto, e, hoy)).ToArray();
        return new MotoClienteDto(moto.Id, moto.Vin, moto.Modelo, moto.CodigoModelo,
            moto.Variante, moto.CodigoVariante, moto.FechaCompra, moto.Origen, moto.AgenciaOrigen,
            moto.EstadoGarantia, servicios, servicios.FirstOrDefault(s => s.Estado != "REALIZADO"), moto.Historial);
    }

    private static ServicioClienteDto PrepararServicio(MotoConsultadaDto moto, EtapaMotoDto etapa, DateOnly hoy)
    {
        var fecha = ReglasMotocicleta.FechaVencimiento(moto.FechaCompra, etapa.Meses);
        var realizado = moto.Historial.FirstOrDefault(h => h.EtapaId == etapa.Id);
        var dias = fecha.DayNumber - hoy.DayNumber;
        var estadoPlazo = ReglasMotocicleta.EstadoSeguimiento(realizado is not null, dias, etapa.DiasAviso);
        var cita = moto.Citas.Where(c => c.Numero == etapa.Numero).OrderBy(c => c.InicioLocal).FirstOrDefault();
        var estado = ReglasTrabajo.EstadoSeguimiento(estadoPlazo,cita?.Estado,realizado is not null);
        return new ServicioClienteDto(etapa.Numero, etapa.Nombre, fecha, estado, dias,
            realizado?.Fecha, realizado?.Kilometraje, realizado is null ? cita?.InicioLocal : null, realizado is null ? cita?.Estado : null, estadoPlazo);
    }
}

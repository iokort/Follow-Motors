using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro.Modelos;
using FollowMotors.Domain.Registro;
using MediatR;
namespace FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;

// Decide las reglas. No contiene SQL ni abre conexiones MySQL.
public sealed class RegistrarClienteMotoHandler(
    IConsultaRegistro consultas, IGuardadoRegistro guardado, IContrasenaHasher hasher)
    : IRequestHandler<RegistrarClienteMotoCommand, RegistroConfirmadoDto>
{
    public async Task<RegistroConfirmadoDto> Handle(RegistrarClienteMotoCommand solicitud,
        CancellationToken ct)
    {
        var vin = ReglasMotocicleta.NormalizarVin(solicitud.Moto.Vin);
        if (await consultas.ExisteVinAsync(vin, ct))
            throw new ConflictoRegistroException("El VIN ya fue registrado.");
        if (solicitud.ClienteExistenteId is Guid clienteId &&
            await consultas.BuscarPorIdAsync(clienteId, ct) is null)
            throw new ExcepcionValidacion("El cliente seleccionado no existe o esta inactivo.");

        var catalogo = await consultas.ObtenerCatalogoAsync(ct);
        var modelo = BuscarModelo(catalogo.Modelos, solicitud.Moto.ModeloId)
            ?? throw new ExcepcionValidacion("El modelo no esta activo en MySQL.");
        if (solicitud.Moto.VarianteId is ulong varianteId &&
            !TieneVariante(modelo.Variantes, varianteId))
            throw new ExcepcionValidacion("La variante no pertenece al modelo seleccionado.");
        if (modelo.Variantes.Count > 0 && solicitud.Moto.VarianteId is null)
            throw new ExcepcionValidacion("Selecciona un color o variante.");
        var plan = BuscarPlan(catalogo.Planes, solicitud.Moto.PlanId)
            ?? throw new ExcepcionValidacion("El plan de mantenimiento no esta vigente.");
        if (!TieneEtapasValidas(plan.Etapas))
            throw new ExcepcionValidacion("El plan debe tener etapa 1 a 3 meses, etapa 2 a 6 y etapa 3 a 12.");

        var nuevo = solicitud.ClienteNuevo;
        var correo = nuevo?.Correo.Trim().ToLowerInvariant();
        if (solicitud.ContrasenaNueva is not null &&
            await consultas.ExisteCuentaAsync(correo!, ct))
            throw new ConflictoRegistroException("Ya existe una cuenta de acceso con ese correo.");

        var registro = new DatosParaGuardar(
            solicitud.ActorId, solicitud.ClienteExistenteId ?? Guid.NewGuid(), Guid.NewGuid(),
            solicitud.ContrasenaNueva is null ? null : Guid.NewGuid(),
            solicitud.ClienteExistenteId,
            nuevo is null ? null : $"{nuevo.Nombre.Trim()} {nuevo.Apellidos.Trim()}",
            nuevo?.Telefono.Trim(), correo,
            solicitud.ContrasenaNueva is null ? null : hasher.GenerarHash(solicitud.ContrasenaNueva),
            vin, solicitud.Moto.FechaCompra, solicitud.Moto.ModeloId,
            solicitud.Moto.VarianteId, solicitud.Moto.PlanId, solicitud.Moto.Origen,
            solicitud.Moto.Origen == "OTRA_AGENCIA" ? solicitud.Moto.AgenciaOrigen?.Trim() : null,
            solicitud.Moto.SoloTaller ? "SIN_REGISTRO" : ReglasMotocicleta.EstadoGarantiaInicial(solicitud.Moto.Origen));
        return await guardado.GuardarAsync(registro, ct);
    }

    private static ModeloDto? BuscarModelo(IReadOnlyList<ModeloDto> modelos, ulong id)
    {
        foreach (var modelo in modelos)
        {
            if (modelo.Id == id)
                return modelo;
        }
        return null;
    }

    private static bool TieneVariante(IReadOnlyList<VarianteDto> variantes, ulong id)
    {
        foreach (var variante in variantes)
        {
            if (variante.Id == id)
                return true;
        }
        return false;
    }

    private static PlanDto? BuscarPlan(IReadOnlyList<PlanDto> planes, ulong id)
    {
        foreach (var plan in planes)
        {
            if (plan.Id == id)
                return plan;
        }
        return null;
    }

    private static bool TieneEtapasValidas(IReadOnlyList<EtapaDto> etapas)
    {
        if (etapas.Count != 3)
            return false;

        // Las tres etapas deben existir una sola vez, sin importar su orden.
        var mesesEsperados = new Dictionary<int, int>
        {
            { 1, 3 },
            { 2, 6 },
            { 3, 12 }
        };

        foreach (var etapa in etapas)
        {
            if (!mesesEsperados.TryGetValue(etapa.NumeroEtapa, out int meses) ||
                etapa.MesesDesdeCompra != meses)
            {
                return false;
            }

            mesesEsperados.Remove(etapa.NumeroEtapa);
        }

        return mesesEsperados.Count == 0;
    }
}

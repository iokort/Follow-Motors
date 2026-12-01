using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;
using FollowMotors.Application.Features.Registro.Modelos;
using FollowMotors.Application.Features.Registro;
using FollowMotors.Domain.Registro;
using FollowMotors.Infrastructure.Services;

// Pruebas puras de reglas y coordinacion (sin base real ni servidor).
public static class PruebasRegistro
{
    public static async Task EjecutarAsync()
    {
        Exigir(ReglasMotocicleta.FechaVencimiento(new DateOnly(2026, 1, 31), 3)
            == new DateOnly(2026, 4, 30), "Sumar meses calendario, ajustando fin de mes.");
        Exigir(ReglasMotocicleta.EstadoGarantiaInicial("PRINCIPAL") == "VIGENTE",
            "Garantia de agencia principal.");
        Exigir(ReglasMotocicleta.EstadoGarantiaInicial("OTRA_AGENCIA") == "PENDIENTE_REVISION",
            "Garantia externa pendiente de revision.");

        var moto = new DatosMotocicleta(" lcepewl1xp6001234 ", new DateOnly(2026, 1, 31),
            1, 2, 3, "PRINCIPAL", null);
        var cliente = new DatosClienteNuevo("Luz", "Ramirez", "4421234567", "luz@example.com");
        var comando = new RegistrarClienteMotoCommand(Guid.NewGuid(), false, null, cliente, moto, null);
        var validador = new RegistrarClienteMotoValidator();
        validador.Validar(comando);
        DebeRechazar(() => validador.Validar(comando with {
            ClienteExistenteId = Guid.NewGuid() }), "No se puede crear y elegir cliente a la vez.");
        DebeRechazar(() => validador.Validar(comando with {
            ContrasenaNueva = "ContrasenaSegura123!" }), "No crear cuenta sin permiso.");
        DebeRechazar(() => validador.Validar(comando with {
            Moto = moto with { Vin = "malo" } }), "VIN malformado.");
        DebeRechazar(() => validador.Validar(comando with {
            Moto = null! }), "Rechazar moto ausente sin NullReferenceException.");
        DebeRechazar(() => validador.Validar(comando with {
            ClienteNuevo = cliente with { Nombre = null! } }), "Nombre nulo debe producir validacion.");
        DebeRechazar(() => validador.Validar(comando with {
            ClienteNuevo = cliente with { Apellidos = null! } }), "Apellidos nulos.");
        DebeRechazar(() => validador.Validar(comando with {
            ClienteNuevo = cliente with { Telefono = null! } }), "Telefono nulo.");
        DebeRechazar(() => validador.Validar(comando with {
            ClienteNuevo = cliente with { Correo = null! } }), "Correo nulo.");
        DebeRechazar(() => validador.Validar(comando with {
            Moto = moto with { Origen = "NO_EXISTE" } }), "Origen desconocido.");
        DebeRechazar(() => validador.Validar(comando with {
            Moto = moto with { FechaCompra = new DateOnly(2030, 1, 1) } }), "Fecha futura.");
        DebeRechazar(() => validador.Validar(comando with {
            Moto = moto with { Origen = "OTRA_AGENCIA", AgenciaOrigen = null } }),
            "Agencia externa obligatoria.");

        var consulta = new ConsultaFalsa();
        var guardado = new GuardadoFalso();
        var handler = new RegistrarClienteMotoHandler(consulta, guardado,
            new Pbkdf2ContrasenaHasher());
        var resultado = await handler.Handle(comando, CancellationToken.None);
        Exigir(guardado.Datos is not null && guardado.Datos.ClienteExistenteId is null &&
            guardado.Datos.Vin == "LCEPEWL1XP6001234" &&
            guardado.Datos.EstadoGarantia == "VIGENTE", "Preparar alta atomica nueva.");
        Exigir(resultado.NumeroCliente == 25, "Devolver numero generado por la persistencia.");

        consulta.VinExiste = true;
        await DebeRechazarAsync<ConflictoRegistroException>(() =>
            handler.Handle(comando, CancellationToken.None));
        Exigir(guardado.Veces == 1, "No guardar nada si VIN ya existe.");
        consulta.VinExiste = false;

        var existente = comando with { ClienteNuevo = null,
            ClienteExistenteId = consulta.Cliente.Id };
        validador.Validar(existente);
        await handler.Handle(existente, CancellationToken.None);
        Exigir(guardado.Datos?.ClienteExistenteId == consulta.Cliente.Id &&
            guardado.Datos.NombreCliente is null, "No duplicar ficha de cliente existente.");

        consulta.Etapas = [new EtapaDto(2, 3, "Primero"),
            new EtapaDto(1, 6, "Segundo"), new EtapaDto(3, 12, "Tercero")];
        var intentosAntes = guardado.Veces;
        await DebeRechazarAsync<ExcepcionValidacion>(() =>
            handler.Handle(comando, CancellationToken.None));
        Exigir(guardado.Veces == intentosAntes,
            "No guardar con etapas intercambiadas aunque los meses sean 3,6,12.");
        consulta.Etapas = [new EtapaDto(1, 3, "Primero"),
            new EtapaDto(2, 6, "Segundo"), new EtapaDto(3, 12, "Tercero")];
        await DebeRechazarAsync<ExcepcionValidacion>(() =>
            handler.Handle(comando with { Moto = moto with { VarianteId = 99 } },
                CancellationToken.None));
        Exigir(guardado.Veces == intentosAntes, "No guardar variante de otro modelo.");
    }

    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception("Fallo: " + mensaje);
    }
    private static void DebeRechazar(Action accion, string mensaje)
    {
        try { accion(); } catch (ExcepcionValidacion) { return; }
        throw new Exception("Fallo: " + mensaje);
    }
    private static async Task DebeRechazarAsync<TError>(Func<Task> accion) where TError : Exception
    {
        try { await accion(); } catch (TError) { return; }
        throw new Exception($"Se esperaba {typeof(TError).Name}.");
    }

    private sealed class GuardadoFalso : IGuardadoRegistro
    {
        public DatosParaGuardar? Datos { get; private set; }
        public int Veces { get; private set; }
        public Task<RegistroConfirmadoDto> GuardarAsync(DatosParaGuardar d, CancellationToken ct)
        {
            Datos = d;
            Veces++;
            return Task.FromResult(new RegistroConfirmadoDto(d.ClienteId, 25, d.MotoId,
                d.Vin, d.EstadoGarantia, d.UsuarioNuevoId.HasValue));
        }
    }
    private sealed class ConsultaFalsa : IConsultaRegistro
    {
        public bool VinExiste { get; set; }
        public IReadOnlyList<EtapaDto> Etapas { get; set; } = [
            new EtapaDto(1, 3, "Primero"), new EtapaDto(2, 6, "Segundo"),
            new EtapaDto(3, 12, "Tercero")];
        public ClienteEncontradoDto Cliente { get; } = new(Guid.NewGuid(), 18,
            "Cliente existente", "correo@example.com", "4421234567", 2);
        public Task<IReadOnlyList<ClienteEncontradoDto>> BuscarClientesAsync(string termino,
            CancellationToken ct) => Task.FromResult<IReadOnlyList<ClienteEncontradoDto>>([Cliente]);
        public Task<ClienteEncontradoDto?> BuscarPorIdAsync(Guid id, CancellationToken ct) =>
            Task.FromResult(id == Cliente.Id ? Cliente : null);
        public Task<bool> ExisteVinAsync(string vin, CancellationToken ct) => Task.FromResult(VinExiste);
        public Task<bool> ExisteCuentaAsync(string correo, CancellationToken ct) => Task.FromResult(false);
        public Task<CatalogoRegistroDto> ObtenerCatalogoAsync(CancellationToken ct) =>
            Task.FromResult(new CatalogoRegistroDto([
                new ModeloDto(1, "300NK", "300NK", [new VarianteDto(2,"AZUL","Azul")])
            ], [new PlanDto(3, "CFMOTO_2026_V1", "Tres servicios", Etapas) ]));
    }
}

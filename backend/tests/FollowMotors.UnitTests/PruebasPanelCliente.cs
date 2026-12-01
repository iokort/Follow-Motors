using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Cliente.Queries.ObtenerPanel;
using FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Infrastructure.Services;

internal static class PruebasPanelCliente
{
    public static async Task EjecutarAsync()
    {
        var usuario = Guid.NewGuid();
        var compra = new DateOnly(2026, 1, 31);
        var moto = new MotoConsultadaDto(Guid.NewGuid(), "PRUEBA12345678", "450 NK", "450NK", "AZUL", "AZUL",
            compra, "FOLLOW_MOTORS", null, "VIGENTE",
            [new(1, 1, 3, 30, "Primer servicio"), new(2, 2, 6, 30, "Segundo servicio"), new(3, 3, 12, 30, "Tercer servicio")],
            [new(Guid.NewGuid(), 1, "Primer servicio", new DateOnly(2026, 5, 15), 1250)], []);
        var repo = new ConsultaFalsa(usuario, new DatosPanelClienteDto(new PerfilClienteDto(5, "Cliente"), [moto]));
        var handler = new ObtenerPanelHandler(repo, new RelojFijo());
        var panel = await handler.Handle(new ObtenerPanelQuery(usuario), CancellationToken.None);
        Exigir(panel.Perfil?.NumeroCliente == 5, "Ficha correcta");
        var resultado = panel.Motos.Single();
        Exigir(resultado.Servicios[0].FechaRecomendada == new DateOnly(2026, 4, 30), "Ajuste de fin de mes");
        Exigir(resultado.Servicios[0].Estado == "REALIZADO" && resultado.Servicios[0].Kilometraje == 1250, "Historial aprobado");
        Exigir(resultado.ProximoServicio?.Numero == 2 && resultado.ProximoServicio.FechaRecomendada == new DateOnly(2026, 7, 31), "Segundo servicio desde compra, no desde servicio anterior");
        Exigir(resultado.ProximoServicio?.Estado == "ATRASADO", "Atraso visible");
        Exigir(resultado.EstadoGarantia == "VIGENTE", "Atraso no modifica garantia");
        Exigir(resultado.Servicios[2].Estado == "PROGRAMADO", "Tercer servicio futuro");
        moto.Citas.Add(new(2,new DateTime(2026,8,20,10,0,0),"CONFIRMADA"));
        var agendado = (await handler.Handle(new ObtenerPanelQuery(usuario),CancellationToken.None)).Motos.Single();
        Exigir(agendado.Servicios[1].Estado=="AGENDADO" && agendado.Servicios[1].EstadoPlazo=="ATRASADO", "Cita y atraso independientes");
        moto.Citas[0]=new(2,new DateTime(2026,8,20,10,0,0),"PENDIENTE");
        var pendiente = (await handler.Handle(new ObtenerPanelQuery(usuario),CancellationToken.None)).Motos.Single();
        Exigir(pendiente.Servicios[1].Estado=="PENDIENTE_VALIDACION" && pendiente.ProximoServicio?.Numero==2, "Sin aprobacion no avanza");
        moto.Citas[0]=new(2,new DateTime(2026,8,20,10,0,0),"RECHAZADO");
        var devuelto = (await handler.Handle(new ObtenerPanelQuery(usuario),CancellationToken.None)).Motos.Single();
        Exigir(devuelto.Servicios[1].Estado=="REQUIERE_CORRECCION", "Trabajo devuelto");
        moto.Historial.Add(new(Guid.NewGuid(),2,"Segundo servicio",new DateOnly(2026,8,20),2000));
        moto.Citas.Clear();
        var aprobado = (await handler.Handle(new ObtenerPanelQuery(usuario),CancellationToken.None)).Motos.Single();
        Exigir(aprobado.Servicios[1].Estado=="REALIZADO" && aprobado.ProximoServicio?.Numero==3, "Aprobacion avanza a tercera etapa");
        var ajeno = await handler.Handle(new ObtenerPanelQuery(Guid.NewGuid()), CancellationToken.None);
        Exigir(ajeno.Perfil is null && ajeno.Motos.Count == 0, "El handler delega identidad y no reutiliza datos del cliente anterior");

        var validador = new ActivarCuentaClienteValidator();
        var command = new ActivarCuentaClienteCommand(Guid.NewGuid(), Guid.NewGuid(), " Cliente@Example.test ", "ClavePrivada123!");
        validador.Validar(command);
        var guardado = new GuardadoCuentaFalso();
        var hasher = new Pbkdf2ContrasenaHasher();
        await new ActivarCuentaClienteHandler(guardado, hasher).Handle(command, CancellationToken.None);
        Exigir(guardado.Correo == "cliente@example.test" && guardado.Cliente == command.ClienteId, "Normaliza correo y vincula ficha seleccionada");
        Exigir(guardado.Hash != command.Contrasena && hasher.Verificar(command.Contrasena, guardado.Hash!), "No guarda contraseña en claro");
        var rechazo = false;
        try { validador.Validar(command with { Contrasena = "corta" }); }
        catch (ExcepcionValidacion) { rechazo = true; }
        Exigir(rechazo, "Contraseña insuficiente rechazada");
    }

    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion) throw new Exception("Fallo de prueba panel: " + mensaje);
    }

    private sealed class RelojFijo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 8, 15, 12, 0, 0, TimeSpan.Zero);
    }
    private sealed class ConsultaFalsa(Guid usuario, DatosPanelClienteDto datos) : IConsultaPanelCliente
    {
        public Task<DatosPanelClienteDto> ObtenerAsync(Guid usuarioId, CancellationToken ct) =>
            Task.FromResult(usuarioId == usuario ? datos : new DatosPanelClienteDto(null, []));
    }
    private sealed class GuardadoCuentaFalso : IGuardadoCuentaCliente
    {
        public Guid Cliente { get; private set; }
        public string? Correo { get; private set; }
        public string? Hash { get; private set; }
        public Task<Guid> ActivarAsync(Guid actorId, Guid clienteId, string correo, string hash, CancellationToken ct)
        {
            Cliente = clienteId; Correo = correo; Hash = hash;
            return Task.FromResult(Guid.NewGuid());
        }
    }
}

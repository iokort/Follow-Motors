using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Common;
using FollowMotors.Application.Features.Agenda.Commands.CrearCita;
using FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
using FollowMotors.Application.Features.Agenda.Modelos;
using FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
using FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
using FollowMotors.Application.Features.Clientes.Modelos;
using FollowMotors.Domain.Agenda;
using FollowMotors.Domain.Registro;
internal static class PruebasPostventa
{
    public static void Ejecutar()
    {
        var compra = new DateOnly(2026, 1, 1);
        Exige(!ReglasEdicionMoto.CambiaIdentidad(compra, 1, null, compra, 1, null));
        Exige(ReglasEdicionMoto.CambiaIdentidad(compra, 1, null, compra, 1, 2));
        Exige(ReglasEdicionMoto.CambiaIdentidad(compra, 1, null, compra.AddDays(1), 1, null));
        Exige(ReglasEdicionMoto.FechaServicioPermitida(compra, compra));
        Exige(!ReglasEdicionMoto.FechaServicioPermitida(compra.AddDays(-1), compra));
        var actor=Guid.NewGuid(); var cliente=Guid.NewGuid(); var moto=Guid.NewGuid();
        var futuro=DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow,"America/Mexico_City").Date.AddDays(2).AddHours(10),DateTimeKind.Unspecified);
        var alta=new CrearCitaCommand(actor,new NuevaCitaDto(moto,null,null,null,null,futuro,60,"Revision","CONSULTA"));
        var validator=new CrearCitaValidator(); validator.Validar(alta);
        Rechaza(()=>validator.Validar(alta with {Datos=alta.Datos with {DuracionMinutos=0}}));
        Rechaza(()=>validator.Validar(alta with {Datos=alta.Datos with {MarcaExterna="Honda"}}));
        Rechaza(()=>validator.Validar(alta with {Datos=alta.Datos with {InicioLocal=futuro.AddDays(-10)}}));
        Rechaza(()=>validator.Validar(alta with {Datos=alta.Datos with {TipoServicio="INVENTADO"}}));
        Exige(FechaAgencia.Hoy(new DateTimeOffset(2026,11,27,5,20,0,TimeSpan.Zero)) == new DateOnly(2026,11,26));
        Exige(ReglasTrabajo.FechaTrabajoPermitida("CONFIRMADA",new DateOnly(2026,11,27),new DateOnly(2026,11,27)));
        Exige(!ReglasTrabajo.FechaTrabajoPermitida("CONFIRMADA",new DateOnly(2026,11,26),new DateOnly(2026,11,27)));
        Exige(!ReglasTrabajo.FechaTrabajoPermitida("PROGRAMADA",new DateOnly(2026,11,27),new DateOnly(2026,11,27)));
        Exige(ReglasTrabajo.PuedeEnviar("CONFIRMADA",null,null,actor));
        Exige(!ReglasTrabajo.PuedeEnviar("PROGRAMADA",null,null,actor));
        Exige(!ReglasTrabajo.PuedeEnviar("CONFIRMADA","PENDIENTE",actor,actor));
        Exige(ReglasTrabajo.PuedeEnviar("CONFIRMADA","RECHAZADO",actor,actor));
        Exige(!ReglasTrabajo.PuedeEnviar("CONFIRMADA","RECHAZADO",cliente,actor));
        Exige(!ReglasTrabajo.PuedeValidar("CONFIRMADA","PENDIENTE",actor,actor));
        Exige(ReglasTrabajo.PuedeValidar("CONFIRMADA","PENDIENTE",actor,cliente));
        Exige(ReglasTrabajo.PuedeEntregar("REALIZADA","APROBADO",actor,actor,false));
        Exige(!ReglasTrabajo.PuedeEntregar("REALIZADA","APROBADO",actor,cliente,false));
        Exige(!ReglasTrabajo.PuedeEntregar("REALIZADA","APROBADO",actor,actor,true));
        Exige(!ReglasTrabajo.PuedeEntregar("CONFIRMADA","PENDIENTE",actor,actor,false));
        Exige(ValidadorEvidencia.EsValida(null));
        Exige(ValidadorEvidencia.EsValida("data:image/jpeg;base64,/9j/"));
        Exige(!ValidadorEvidencia.EsValida("data:text/html;base64,PHNjcmlwdD4="));
        Exige(!ValidadorEvidencia.EsValida("data:image/png;base64,AAAA"));
        var reporte=new FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte.ObtenerReporteValidator();
        reporte.Validar(new(new DateOnly(2028,1,1),new DateOnly(2028,12,31),actor));
        Rechaza(()=>reporte.Validar(new(new DateOnly(2026,1,1),new DateOnly(2028,1,1),null)));
        Exige(ReglasTrabajo.RequiereJustificacion(true,5));
        Exige(ReglasTrabajo.RequiereJustificacion(false,0));
        Exige(!ReglasTrabajo.RequiereJustificacion(true,0));
        Exige(ReglasCita.NumeroEtapa("TERCER_SERVICIO")==3 && ReglasCita.NumeroEtapa("REPARACION")==null);
        Exige(ReglasCita.PuntosCarga("PRIMER_SERVICIO")==1);
        Exige(ReglasCita.PuntosCarga("SEGUNDO_SERVICIO")==2);
        Exige(ReglasCita.PuntosCarga("TERCER_SERVICIO")==3);
        Exige(ReglasCita.PuntosCarga("REPARACION")==1);
        Exige(ReglasCita.PermiteCambio("PROGRAMADA","CONFIRMADA"));
        Exige(ReglasCita.PermiteCambio("CONFIRMADA","PROGRAMADA"));
        Exige(!ReglasCita.PermiteCambio("CANCELADA","PROGRAMADA"));
        Exige(!ReglasCita.PermiteCambio("PROGRAMADA","REALIZADA"));
        Exige(ReglasCita.SeTraslapan(futuro,60,futuro.AddMinutes(30),30));
        Exige(!ReglasCita.SeTraslapan(futuro,60,futuro.AddMinutes(60),30));
        new CambiarCitaValidator().Validar(new(actor,Guid.NewGuid(),new("REPROGRAMAR","CONFIRMADA",futuro,futuro.AddHours(1),60,"Servicio","SEGUNDO_SERVICIO")));
        var ed=new EditarClienteValidator(); var cmd=new EditarClienteCommand(actor,cliente,new("Nombre Apellido","4271234567","cliente@example.test")); ed.Validar(cmd);
        Rechaza(()=>ed.Validar(cmd with {Datos=cmd.Datos with {Correo="invalido"}}));
        var vm=new EditarMotoValidator(); var edit=new EditarMotoCommand(actor,cliente,moto,new("VIN123456789",1,1,new DateOnly(2020,1,1))); vm.Validar(edit);
        Rechaza(()=>vm.Validar(edit with {Datos=edit.Datos with {Vin="!"}}));
    }
    private static void Exige(bool ok) {if(!ok)throw new Exception("Fallo de prueba postventa");}
    private static void Rechaza(Action a){try{a();}catch(ExcepcionValidacion){return;}throw new Exception("Se esperaba validacion");}
}

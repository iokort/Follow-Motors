using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Reportes.Queries.ObtenerReporte;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Clientes.Commands.EditarCliente;
using FollowMotors.Application.Features.Clientes.Commands.EditarMoto;
using FollowMotors.Application.Features.Clientes.Commands.RegistrarServicioTaller;
using FollowMotors.Application.Features.Agenda.Commands.CrearCita;
using FollowMotors.Application.Features.Agenda.Commands.CambiarCita;
using FollowMotors.Application.Features.Agenda.Queries.ListarCitas;
using FollowMotors.Application.Features.Taller.Commands.CompletarTrabajo;
using FollowMotors.Application.Features.Taller.Commands.ValidarTrabajo;
using FollowMotors.Application.Features.Taller.Commands.CrearMecanico;
using FollowMotors.Infrastructure.Persistence.Repositories;
namespace FollowMotors.Api.Registro;
public static class ConfiguracionPostventa
{
    public static IServiceCollection AgregarPostventa(this IServiceCollection servicios)
    {
        servicios.AddScoped<IConsultaReportes>(p=>new MySqlReportesConsultasRepository(Cadena(p)));
        servicios.AddTransient<IValidador<ObtenerReporteQuery>,ObtenerReporteValidator>();
        servicios.AddScoped<IConsultaDirectorio>(p=>new MySqlDirectorioConsultasRepository(Cadena(p)));
        servicios.AddScoped<IGuardadoClientes>(p=>new MySqlClientesGuardadoRepository(Cadena(p)));
        servicios.AddScoped<IConsultaAgenda>(p=>new MySqlAgendaConsultasRepository(Cadena(p)));
        servicios.AddScoped<IGuardadoAgenda>(p=>new MySqlAgendaGuardadoRepository(Cadena(p)));
        servicios.AddTransient<IValidador<EditarClienteCommand>,EditarClienteValidator>();
        servicios.AddTransient<IValidador<EditarMotoCommand>,EditarMotoValidator>();
        servicios.AddTransient<IValidador<RegistrarServicioTallerCommand>,RegistrarServicioTallerValidator>();
        servicios.AddTransient<IValidador<CrearCitaCommand>,CrearCitaValidator>();
        servicios.AddTransient<IValidador<CambiarCitaCommand>,CambiarCitaValidator>();
        servicios.AddTransient<IValidador<ListarCitasQuery>,ListarCitasValidator>();
        servicios.AddScoped<IGuardadoMecanico>(p=>new MySqlMecanicoGuardadoRepository(Cadena(p)));
        servicios.AddScoped<IConsultaEvidencia>(p=>new MySqlEvidenciaConsultasRepository(Cadena(p)));
        servicios.AddScoped<IGuardadoTaller>(p=>new MySqlTallerGuardadoRepository(Cadena(p)));
        servicios.AddTransient<IValidador<CompletarTrabajoCommand>,CompletarTrabajoValidator>();
        servicios.AddTransient<IValidador<ValidarTrabajoCommand>,ValidarTrabajoValidator>();
        servicios.AddTransient<IValidador<CrearMecanicoCommand>,CrearMecanicoValidator>();
        return servicios;
    }
    private static string Cadena(IServiceProvider p)=>p.GetRequiredService<IConfiguration>().GetConnectionString("FollowMotors") ?? throw new InvalidOperationException("Configura ConnectionStrings:FollowMotors en user-secrets.");
}

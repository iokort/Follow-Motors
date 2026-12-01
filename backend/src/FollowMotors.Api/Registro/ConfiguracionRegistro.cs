using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Features.Registro.Commands.ActivarCuentaCliente;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro.Commands.RegistrarClienteMoto;
using FollowMotors.Application.Features.Registro.Queries.BuscarClientes;
using FollowMotors.Infrastructure.Persistence.Repositories;
namespace FollowMotors.Api.Registro;

public static class ConfiguracionRegistro
{
    public static IServiceCollection AgregarRegistro(this IServiceCollection servicios)
    {
        servicios.AddScoped<ServicioRegistroHttp>();
        servicios.AddTransient<IValidador<BuscarClientesQuery>, BuscarClientesValidator>();
        servicios.AddTransient<IValidador<RegistrarClienteMotoCommand>, RegistrarClienteMotoValidator>();
        servicios.AddScoped<IConsultaRegistro>(proveedor => new MySqlRegistroConsultasRepository(
            proveedor.GetRequiredService<IConfiguration>().GetConnectionString("FollowMotors")
            ?? throw new InvalidOperationException("Configura ConnectionStrings:FollowMotors en user-secrets.")));
        servicios.AddTransient<IValidador<ActivarCuentaClienteCommand>, ActivarCuentaClienteValidator>();
        servicios.AddScoped<MySqlRegistroGuardadoRepository>(proveedor => new MySqlRegistroGuardadoRepository(
            proveedor.GetRequiredService<IConfiguration>().GetConnectionString("FollowMotors")
            ?? throw new InvalidOperationException("Configura ConnectionStrings:FollowMotors en user-secrets.")));
        servicios.AddScoped<IGuardadoRegistro>(p => p.GetRequiredService<MySqlRegistroGuardadoRepository>());
        servicios.AddScoped<IGuardadoCuentaCliente>(p => p.GetRequiredService<MySqlRegistroGuardadoRepository>());
        return servicios;
    }
}

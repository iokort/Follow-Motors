using System.Threading.RateLimiting;
using FollowMotors.Api.Autenticacion;
using FollowMotors.Api.Inicializacion;
using FollowMotors.Api.Middleware;
using FollowMotors.Api.Registro;
using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;
using FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;
using FollowMotors.Infrastructure.Persistence.Repositories;
using FollowMotors.Infrastructure.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(opciones =>
{
    // JSON incorrecto o propiedades obligatorias ausentes -> 400 uniforme.
    opciones.InvalidModelStateResponseFactory = _ => new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
        new { mensaje = "Solicitud invalida. Revisa los campos y los tipos de datos." });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErrores>();

builder.Services.AddMediatR(configuracion =>
{
    configuracion.RegisterServicesFromAssembly(typeof(IniciarSesionCommand).Assembly);
    configuracion.AddOpenBehavior(typeof(ComportamientoValidacion<,>));
});
builder.Services.AddTransient<IValidador<IniciarSesionCommand>, IniciarSesionValidator>();
builder.Services.AddTransient<IValidador<CrearGerenteInicialCommand>, CrearGerenteInicialValidator>();
builder.Services.AddSingleton<IContrasenaHasher, Pbkdf2ContrasenaHasher>();
builder.Services.AddScoped<IUsuarioRepository>(proveedor =>
    new MySqlUsuarioRepository(proveedor.GetRequiredService<IConfiguration>()
        .GetConnectionString("FollowMotors")
        ?? throw new InvalidOperationException(
            "Configura ConnectionStrings:FollowMotors para follow_motors_v4_dev en user-secrets.")));

builder.Services.AgregarRegistro();
builder.Services.AgregarPostventa();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddScoped<IConsultaPanelCliente>(proveedor => new MySqlPanelClienteConsultasRepository(
    proveedor.GetRequiredService<IConfiguration>().GetConnectionString("FollowMotors")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:FollowMotors en user-secrets.")));
builder.Services.AddScoped<ServicioSesionHttp>();
builder.Services.AddScoped<ValidarSesionCookie>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "FollowMotors.Sesion";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SameSite = SameSiteMode.Strict;
        opciones.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
        opciones.EventsType = typeof(ValidarSesionCookie);
    });
builder.Services.AddAuthorization(opciones =>
{
    opciones.AddPolicy("ReportesSupervision",p=>p.RequireRole("GERENTE","DIRECTOR").RequireClaim("permiso","reportes.ver"));
    opciones.AddPolicy("TallerMecanico",p=>p.RequireRole("MECANICO").RequireClaim("permiso","agenda.ver").RequireClaim("permiso","trabajos.registrar").RequireClaim("permiso","trabajos.ver"));
    opciones.AddPolicy("ValidarTaller",p=>p.RequireRole("GERENTE").RequireClaim("permiso","trabajos.validar").RequireClaim("permiso","trabajos.evaluar_atraso").RequireClaim("permiso","trabajos.ver"));
    opciones.AddPolicy("CrearMecanico",p=>p.RequireRole("GERENTE").RequireClaim("permiso","usuarios.crear"));
    opciones.AddPolicy("DirectorioGerente", p=>p.RequireRole("GERENTE").RequireClaim("permiso","motocicletas.ver").RequireClaim("permiso","clientes.editar"));
    opciones.AddPolicy("EditarClientes", p=>p.RequireRole("GERENTE").RequireClaim("permiso","clientes.editar"));
    opciones.AddPolicy("EditarMotos", p=>p.RequireRole("GERENTE").RequireClaim("permiso","motocicletas.registrar").RequireClaim("permiso","clientes.editar"));
    opciones.AddPolicy("RegistrarTaller", p=>p.RequireRole("GERENTE").RequireClaim("permiso","trabajos.registrar").RequireClaim("permiso","trabajos.validar"));
    opciones.AddPolicy("ConsultarAgendaGerente", p=>p.RequireRole("GERENTE").RequireClaim("permiso","agenda.ver"));
    opciones.AddPolicy("CrearCitaGerente", p=>p.RequireRole("GERENTE").RequireClaim("permiso","agenda.crear"));
    opciones.AddPolicy("ModificarCitaGerente", p=>p.RequireRole("GERENTE").RequireClaim("permiso","agenda.modificar"));
    opciones.AddPolicy("ConsultarPanelCliente", politica => politica.RequireAuthenticatedUser()
        .RequireRole("CLIENTE").RequireClaim("permiso", "motocicletas.ver")
        .RequireClaim("permiso", "trabajos.ver").RequireClaim("permiso", "garantias.ver"));
    opciones.AddPolicy("CrearCuentaCliente", politica => politica.RequireAuthenticatedUser()
        .RequireClaim("permiso", "usuarios.crear"));
    opciones.AddPolicy("RegistrarClienteMoto", politica => politica.RequireAuthenticatedUser()
        .RequireClaim("permiso", "clientes.registrar")
        .RequireClaim("permiso", "motocicletas.registrar"));
});
builder.Services.AddAntiforgery(opciones =>
{
    opciones.HeaderName = "X-CSRF-TOKEN";
    opciones.Cookie.Name = "FollowMotors.Csrf";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SameSite = SameSiteMode.Strict;
    opciones.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.AddPolicy("inicio-sesion", contexto => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocido",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});

var app = builder.Build();

// Crear el primer gerente por consola, nunca mediante un endpoint publico.
if (args.Length == 2 && (args[0] == "--crear-gerente" || args[0] == "--crear-director"))
{
    await CreadorGerenteInicial.EjecutarAsync(app.Services, args[1], args[0]=="--crear-director"?"DIRECTOR":"GERENTE");
    return;
}

app.UseExceptionHandler();
if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Antifalsificacion para las peticiones POST/PUT/PATCH/DELETE de /api.
app.Use(async (contexto, siguiente) =>
{
    var esApi = contexto.Request.Path.StartsWithSegments("/api");
    var modifica = !(HttpMethods.IsGet(contexto.Request.Method) ||
        HttpMethods.IsHead(contexto.Request.Method) ||
        HttpMethods.IsOptions(contexto.Request.Method));
    if (esApi && modifica)
    {
        var antifalsificacion = contexto.RequestServices.GetRequiredService<IAntiforgery>();
        try { await antifalsificacion.ValidateRequestAsync(contexto); }
        catch (AntiforgeryValidationException)
        {
            contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
            await contexto.Response.WriteAsJsonAsync(new { mensaje = "Solicitud de seguridad inválida." });
            return;
        }
    }
    await siguiente();
});

app.MapControllers();
app.Run();

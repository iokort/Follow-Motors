using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;
using FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;
using FollowMotors.Domain.Entities;
using FollowMotors.Infrastructure.Services;

// Pruebas de negocio sin servidor HTTP ni conexión MySQL.
// Ejecutar: dotnet run --project backend/tests/FollowMotors.UnitTests
var hasher = new Pbkdf2ContrasenaHasher();
const string contrasena = "ClaveDePruebaSegura123!";
var hash = hasher.GenerarHash(contrasena);
Exigir(hash != contrasena && !hash.Contains(contrasena), "Nunca guardar contraseña en claro.");
Exigir(hasher.Verificar(contrasena, hash), "Hash debe verificar la contraseña correcta.");
Exigir(!hasher.Verificar("no coincide", hash), "El hash debe rechazar otra contraseña.");
Exigir(!hasher.Verificar(contrasena, "valor_invalido"), "Debe rechazar hashes malformados.");

var correo = "gerente@followmotors.test";
var usuario = new Usuario(Guid.NewGuid(), "Gerente de prueba", correo, hash,
    true, ["GERENTE"], ["clientes.registrar", "agenda.ver"]);
var repo = new RepositorioFalso(usuario);
var handler = new IniciarSesionHandler(repo, hasher);
var validador = new IniciarSesionValidator();
validador.Validar(new IniciarSesionCommand(" " + correo + " ", contrasena));
var resultado = await handler.Handle(
    new IniciarSesionCommand("  GERENTE@FOLLOWMOTORS.TEST  ", contrasena), CancellationToken.None);
Exigir(resultado.Id == usuario.Id, "Debe devolver el UUID del usuario.");
Exigir(resultado.Roles.Contains("GERENTE"), "Debe recibir roles configurados.");
Exigir(resultado.Permisos.Contains("clientes.registrar"), "Debe recibir permisos configurados.");
Exigir(repo.UltimoCorreo == correo, "Debe normalizar correo antes de consultar.");

await DebeFallar<CredencialesInvalidasException>(async () =>
    await handler.Handle(new IniciarSesionCommand(correo, "incorrecta"), CancellationToken.None));
await DebeFallar<CredencialesInvalidasException>(async () =>
    await new IniciarSesionHandler(new RepositorioFalso(null), hasher)
        .Handle(new IniciarSesionCommand(correo, contrasena), CancellationToken.None));
await DebeFallar<CredencialesInvalidasException>(async () =>
    await new IniciarSesionHandler(new RepositorioFalso(usuario with { Activo = false }), hasher)
        .Handle(new IniciarSesionCommand(correo, contrasena), CancellationToken.None));
await DebeFallar<CredencialesInvalidasException>(async () =>
    await new IniciarSesionHandler(new RepositorioFalso(usuario with { Roles = [] }), hasher)
        .Handle(new IniciarSesionCommand(correo, contrasena), CancellationToken.None));

var validadorGerente = new CrearGerenteInicialValidator();
validadorGerente.Validar(new CrearGerenteInicialCommand("Prueba", correo, contrasena));
await DebeFallar<ExcepcionValidacion>(() =>
{
    validadorGerente.Validar(new CrearGerenteInicialCommand("Prueba", correo, "corta"));
    return Task.CompletedTask;
});

await PruebasRegistro.EjecutarAsync();
await PruebasPanelCliente.EjecutarAsync();
PruebasPostventa.Ejecutar();
Console.WriteLine("OK: login, registro, activacion de cuenta y panel cliente comprobados sin MySQL.");

static void Exigir(bool condicion, string mensaje)
{
    if (!condicion) throw new Exception("Fallo de prueba: " + mensaje);
}

static async Task DebeFallar<TError>(Func<Task> operacion) where TError : Exception
{
    try { await operacion(); }
    catch (TError) { return; }
    throw new Exception($"Fallo de prueba: se esperaba {typeof(TError).Name}.");
}

internal sealed class RepositorioFalso(Usuario? usuario) : IUsuarioRepository
{
    public string? UltimoCorreo { get; private set; }

    public Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancelacion)
    {
        UltimoCorreo = correo;
        return Task.FromResult(usuario?.Correo == correo ? usuario : null);
    }

    public Task<Usuario?> ObtenerPorIdAsync(Guid id, CancellationToken cancelacion) =>
        Task.FromResult(usuario?.Id == id ? usuario : null);

    public Task CrearPrimerDirectorAsync(string nombre,string correo,string hash,CancellationToken ct)=>throw new NotSupportedException();

    public Task CrearPrimerGerenteAsync(
        string nombre, string correo, string hash, CancellationToken cancelacion) =>
        throw new NotSupportedException("No se escribe en la base durante pruebas unitarias.");
}

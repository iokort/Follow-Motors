using System.Security.Claims;
using FollowMotors.Application.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FollowMotors.Api.Autenticacion;

// Si la cuenta se desactiva o sus roles/permisos cambian, la cookie deja de ser valida.
public sealed class ValidarSesionCookie(IUsuarioRepository usuarios) : CookieAuthenticationEvents
{
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> contexto)
    {
        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> contexto)
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext contexto)
    {
        var identidad = contexto.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(identidad, out var id))
        {
            await RechazarAsync(contexto);
            return;
        }

        var usuario = await usuarios.ObtenerPorIdAsync(id, contexto.HttpContext.RequestAborted);
        if (usuario is null || !usuario.Activo || usuario.Roles.Count == 0 ||
            !MismosValores(usuario.Roles,
                contexto.Principal!.FindAll(ClaimTypes.Role).Select(c => c.Value)) ||
            !MismosValores(usuario.Permisos,
                contexto.Principal.FindAll("permiso").Select(c => c.Value)))
        {
            await RechazarAsync(contexto);
            return;
        }
        // Actualizamos los datos no sensibles sin invalidar la sesion.
        if (contexto.Principal?.Identity?.Name != usuario.Nombre ||
            contexto.Principal.FindFirstValue(ClaimTypes.Email) != usuario.Correo)
        {
            contexto.ReplacePrincipal(CreadorPrincipal.Crear(
                usuario.Id, usuario.Nombre, usuario.Correo, usuario.Roles, usuario.Permisos));
            contexto.ShouldRenew = true;
        }
    }

    private static bool MismosValores(IEnumerable<string> actual, IEnumerable<string> cookie) =>
        new HashSet<string>(actual, StringComparer.Ordinal)
            .SetEquals(cookie);

    private static async Task RechazarAsync(CookieValidatePrincipalContext contexto)
    {
        contexto.RejectPrincipal();
        await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}

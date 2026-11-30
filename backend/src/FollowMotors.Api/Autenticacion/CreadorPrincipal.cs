using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FollowMotors.Api.Autenticacion;

// Adaptador HTTP: construye claims a partir de datos ya autorizados por el Handler.
public static class CreadorPrincipal
{
    public static ClaimsPrincipal Crear(
        Guid id, string nombre, string correo,
        IEnumerable<string> roles, IEnumerable<string> permisos)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString("D")),
            new(ClaimTypes.Name, nombre),
            new(ClaimTypes.Email, correo)
        };
        claims.AddRange(roles.Select(rol => new Claim(ClaimTypes.Role, rol)));
        claims.AddRange(permisos.Select(permiso => new Claim("permiso", permiso)));
        return new ClaimsPrincipal(new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }
}

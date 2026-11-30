using System.Security.Claims;
using FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;
using MediatR;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FollowMotors.Api.Autenticacion;

// DTO del protocolo HTTP, no una entidad de negocio.
public sealed record TokenCsrfDto(string Token);

/// <summary>
/// Adaptador de autenticacion HTTP: conecta Mediator con cookies, claims y antifalsificacion.
/// No valida credenciales ni consulta la base de datos; eso corresponde a Application e Infrastructure.
/// </summary>
public sealed class ServicioSesionHttp(ISender mediador, IAntiforgery antifalsificacion)
{
    public TokenCsrfDto ObtenerTokenCsrf(HttpContext contexto)
    {
        var token = antifalsificacion.GetAndStoreTokens(contexto).RequestToken
            ?? throw new InvalidOperationException("No fue posible generar el token CSRF.");
        return new TokenCsrfDto(token);
    }

    public async Task<ResultadoLogin> IniciarSesionAsync(
        HttpContext contexto, IniciarSesionCommand comando, CancellationToken cancellationToken)
    {
        // Mediator ejecuta Validator -> Handler -> IUsuarioRepository -> MySQL.
        var resultado = await mediador.Send(comando, cancellationToken);
        var principal = CreadorPrincipal.Crear(
            resultado.Id, resultado.Nombre, resultado.Correo, resultado.Roles, resultado.Permisos);
        await contexto.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return resultado;
    }

    public ResultadoLogin ObtenerSesion(ClaimsPrincipal usuario)
    {
        // El middleware de cookies valida antes que [Authorize] permita este endpoint.
        var id = Guid.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("La sesion no contiene un identificador."));
        return new ResultadoLogin(
            id,
            usuario.Identity?.Name ?? string.Empty,
            usuario.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            usuario.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray(),
            usuario.FindAll("permiso").Select(claim => claim.Value).ToArray());
    }

    public Task CerrarSesionAsync(HttpContext contexto) =>
        contexto.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}

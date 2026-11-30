using FollowMotors.Api.Autenticacion;
using FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FollowMotors.Api.Controllers;

// Responsabilidad: definir rutas HTTP, delegar y devolver resultados HTTP.
// La logica tecnica de cookies, claims y CSRF vive en ServicioSesionHttp.
[ApiController]
[Route("api/auth")]
public sealed class AuthController(ServicioSesionHttp sesiones) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("csrf")]
    public ActionResult<TokenCsrfDto> ObtenerTokenCsrf() =>
        Ok(sesiones.ObtenerTokenCsrf(HttpContext));

    [AllowAnonymous]
    [EnableRateLimiting("inicio-sesion")]
    [HttpPost("login")]
    public async Task<ActionResult<ResultadoLogin>> IniciarSesion(
        [FromBody] IniciarSesionCommand comando, CancellationToken cancellationToken) =>
        Ok(await sesiones.IniciarSesionAsync(HttpContext, comando, cancellationToken));

    [Authorize]
    [HttpGet("sesion")]
    public ActionResult<ResultadoLogin> ObtenerSesion() =>
        Ok(sesiones.ObtenerSesion(User));

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> CerrarSesion()
    {
        await sesiones.CerrarSesionAsync(HttpContext);
        return NoContent();
    }
}

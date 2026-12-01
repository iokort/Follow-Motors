using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Autenticacion.Commands.IniciarSesion;
using FollowMotors.Application.Features.Registro;
using Microsoft.AspNetCore.Diagnostics;

namespace FollowMotors.Api.Middleware;

public sealed class ManejadorErrores(ILogger<ManejadorErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception error, CancellationToken cancellationToken)
    {
        var (estado, mensaje) = error switch
        {
            ExcepcionValidacion => (StatusCodes.Status400BadRequest, error.Message),
            ConflictoRegistroException => (StatusCodes.Status409Conflict, error.Message),
            CredencialesInvalidasException => (StatusCodes.Status401Unauthorized, error.Message),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado.")
        };
        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(error, "Error inesperado procesando la petición.");

        contexto.Response.StatusCode = estado;
        await contexto.Response.WriteAsJsonAsync(new { mensaje }, cancellationToken);
        return true;
    }
}

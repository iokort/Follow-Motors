using FollowMotors.Application.Features.Registro.Modelos;
namespace FollowMotors.Application.Abstractions;

public interface IGuardadoRegistro
{
    // Infrastructure abre una transaccion y revierte TODO ante cualquier fallo.
    Task<RegistroConfirmadoDto> GuardarAsync(DatosParaGuardar datos, CancellationToken ct);
}

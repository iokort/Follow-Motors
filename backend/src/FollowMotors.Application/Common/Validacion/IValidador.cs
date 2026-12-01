namespace FollowMotors.Application.Common.Validacion;

public interface IValidador<in TSolicitud>
{
    void Validar(TSolicitud solicitud);
}

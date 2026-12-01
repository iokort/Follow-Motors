using FollowMotors.Application.Common.Validacion;
namespace FollowMotors.Application.Features.Registro.Queries.BuscarClientes;
public sealed class BuscarClientesValidator : IValidador<BuscarClientesQuery>
{
    public void Validar(BuscarClientesQuery consulta)
    {
        if (string.IsNullOrWhiteSpace(consulta.Termino) || consulta.Termino.Length > 254)
            throw new ExcepcionValidacion("Introduce el correo o numero de cliente.");
    }
}

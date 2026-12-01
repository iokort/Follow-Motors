using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common;
using FollowMotors.Application.Features.Clientes.Modelos;
using MediatR;
namespace FollowMotors.Application.Features.Clientes.Queries.ObtenerDirectorio;
public sealed class ObtenerDirectorioHandler(IConsultaDirectorio consultas, TimeProvider reloj) : IRequestHandler<ObtenerDirectorioQuery, IReadOnlyList<FichaClienteDto>>
{
    public async Task<IReadOnlyList<FichaClienteDto>> Handle(ObtenerDirectorioQuery solicitud, CancellationToken ct)
    {
        var datos = await consultas.ObtenerAsync(ct);
        var hoy = FechaAgencia.Hoy(reloj.GetUtcNow());
        var fichas = new Dictionary<Guid, FichaClienteDto>();
        foreach (var cliente in datos.Clientes)
        {
            fichas.Add(cliente.Id, cliente);
        }
        foreach (var u in datos.Unidades)
            fichas[u.ClienteId].Motos.Add(new UnidadDirectorioDto(u.ClienteId, u.ModeloId, u.VarianteId, u.FechaCompraEditable, SeguimientoMotocicleta.PrepararMoto(u.Moto, hoy)));
        return datos.Clientes;
    }
}

using FollowMotors.Application.Abstractions;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlEvidenciaConsultasRepository(string cadenaConexion):IConsultaEvidencia
{
    public async Task<string?> ObtenerAsync(Guid trabajo,Guid? tecnico,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var cmd=Crear(cn,null,"SELECT evidencia_foto FROM trabajos WHERE id=@id AND (@tecnico IS NULL OR mecanico_id=@tecnico);",("@id",trabajo.ToString("D")),("@tecnico",tecnico?.ToString("D")));
        var dato=await cmd.ExecuteScalarAsync(ct);
        return dato is string foto?foto:null;
    }
}

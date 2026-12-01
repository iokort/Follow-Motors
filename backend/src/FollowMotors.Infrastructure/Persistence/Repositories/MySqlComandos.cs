using System.Text.Json;
using MySqlConnector;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
internal static class MySqlComandos
{
    internal static MySqlCommand Crear(MySqlConnection cn, MySqlTransaction? trx, string sql, params (string Nombre, object? Valor)[] parametros)
    {
        var cmd = cn.CreateCommand(); cmd.Transaction = trx; cmd.CommandText = sql;
        foreach (var (nombre, valor) in parametros) cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        return cmd;
    }
    internal static string? Texto(MySqlDataReader r, int i)
    {
        if (r.IsDBNull(i))
            return null;

        return r.GetString(i);
    }
    internal static async Task Auditar(MySqlConnection cn, MySqlTransaction trx, Guid actor, string accion, string entidad, Guid id, object detalle, CancellationToken ct)
    {
        await using var cmd = Crear(cn, trx, """
            INSERT INTO auditoria (id,actor_tipo,actor_id,accion,entidad,entidad_id,detalle)
            VALUES (@id,'USUARIO',@actor,@accion,@entidad,@referencia,@detalle);
            """, ("@id", Guid.NewGuid().ToString("D")), ("@actor", actor.ToString("D")), ("@accion", accion), ("@entidad", entidad), ("@referencia", id.ToString("D")), ("@detalle", JsonSerializer.Serialize(detalle)));
        await cmd.ExecuteNonQueryAsync(ct);
    }
    internal static async Task<object?> Escalar(MySqlConnection cn, MySqlTransaction trx, CancellationToken ct, string sql, params (string, object?)[] parametros)
    {
        await using var cmd = Crear(cn, trx, sql, parametros);
        return await cmd.ExecuteScalarAsync(ct);
    }
    internal static async Task Ejecutar(MySqlConnection cn, MySqlTransaction trx, CancellationToken ct, string sql, params (string, object?)[] parametros)
    {
        await using var cmd = Crear(cn, trx, sql, parametros);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}

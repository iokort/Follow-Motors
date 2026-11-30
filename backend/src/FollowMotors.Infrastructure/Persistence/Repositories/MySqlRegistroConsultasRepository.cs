using FollowMotors.Application.Features.Registro.Modelos;
using FollowMotors.Application.Abstractions;
using MySqlConnector;
namespace FollowMotors.Infrastructure.Persistence.Repositories;

public sealed class MySqlRegistroConsultasRepository(string cadenaConexion) : IConsultaRegistro
{
    public async Task<IReadOnlyList<ClienteEncontradoDto>> BuscarClientesAsync(
        string termino, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var consulta = conexion.CreateCommand();
        // Numero visible FM-00001, numero sin prefijo o correo exacto.
        var texto = termino.Trim();
        if (texto.StartsWith("FM-", StringComparison.OrdinalIgnoreCase)) texto = texto[3..];
        if (long.TryParse(texto, out var numero) && numero > 0)
        {
            consulta.CommandText = """
                SELECT c.id, c.numero_cliente, c.nombre, c.correo_contacto, c.telefono,
                       (SELECT COUNT(*) FROM historial_propietarios h
                        WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL) AS motos, c.usuario_id IS NOT NULL AS tiene_cuenta
                FROM clientes c WHERE c.activo = TRUE AND c.numero_cliente=@valor LIMIT 20;
                """;
            consulta.Parameters.AddWithValue("@valor", numero);
        }
        else
        {
            consulta.CommandText = """
                SELECT c.id, c.numero_cliente, c.nombre, c.correo_contacto, c.telefono,
                       (SELECT COUNT(*) FROM historial_propietarios h
                        WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL) AS motos, c.usuario_id IS NOT NULL AS tiene_cuenta
                FROM clientes c
                WHERE c.activo = TRUE AND LOWER(TRIM(c.correo_contacto))=@correo
                ORDER BY c.numero_cliente LIMIT 20;
                """;
            consulta.Parameters.AddWithValue("@correo", termino.Trim().ToLowerInvariant());
        }
        var encontrados = new List<ClienteEncontradoDto>();
        await using var lector = await consulta.ExecuteReaderAsync(ct);
        while (await lector.ReadAsync(ct)) encontrados.Add(LeerCliente(lector));
        return encontrados;
    }

    public async Task<ClienteEncontradoDto?> BuscarPorIdAsync(Guid id, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var consulta = conexion.CreateCommand();
        consulta.CommandText = """
            SELECT c.id, c.numero_cliente, c.nombre, c.correo_contacto, c.telefono,
                   (SELECT COUNT(*) FROM historial_propietarios h
                    WHERE h.cliente_id=c.id AND h.fecha_fin IS NULL) AS motos, c.usuario_id IS NOT NULL AS tiene_cuenta
            FROM clientes c WHERE c.activo = TRUE AND c.id=@id LIMIT 1;
            """;
        consulta.Parameters.AddWithValue("@id", id.ToString("D"));
        await using var lector = await consulta.ExecuteReaderAsync(ct);
        return await lector.ReadAsync(ct) ? LeerCliente(lector) : null;
    }

    private static ClienteEncontradoDto LeerCliente(MySqlDataReader lector)
    {
        return new ClienteEncontradoDto(
            lector.GetGuid(0), Convert.ToInt64(lector.GetValue(1)), lector.GetString(2),
            lector.IsDBNull(3) ? null : lector.GetString(3),
            lector.IsDBNull(4) ? null : lector.GetString(4), checked((int)lector.GetInt64(5)),
            lector.GetBoolean(6));
    }

    public async Task<bool> ExisteVinAsync(string vin, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var consulta = conexion.CreateCommand();
        consulta.CommandText = "SELECT EXISTS(SELECT 1 FROM motocicletas WHERE vin=@vin)";
        consulta.Parameters.AddWithValue("@vin", vin);
        return Convert.ToInt32(await consulta.ExecuteScalarAsync(ct)) == 1;
    }

    public async Task<bool> ExisteCuentaAsync(string correo, CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await using var consulta = conexion.CreateCommand();
        consulta.CommandText = "SELECT EXISTS(SELECT 1 FROM usuarios WHERE correo=@correo)";
        consulta.Parameters.AddWithValue("@correo", correo);
        return Convert.ToInt32(await consulta.ExecuteScalarAsync(ct)) == 1;
    }

    public async Task<CatalogoRegistroDto> ObtenerCatalogoAsync(CancellationToken ct)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        var modelos = new List<ModeloDto>();
        await using (var comando = conexion.CreateCommand())
        {
            comando.CommandText = """
                SELECT m.id, m.codigo, m.nombre, v.id, v.codigo, v.nombre
                FROM modelos_cfmoto m
                LEFT JOIN variantes_cfmoto v ON v.modelo_id=m.id AND v.activo=TRUE
                WHERE m.activo=TRUE ORDER BY m.nombre, v.nombre;
                """;
            await using var lector = await comando.ExecuteReaderAsync(ct);
            ulong actual = 0;
            List<VarianteDto> variantes = [];
            while (await lector.ReadAsync(ct))
            {
                var id = lector.GetUInt64(0);
                if (id != actual)
                {
                    variantes = [];
                    modelos.Add(new ModeloDto(id, lector.GetString(1), lector.GetString(2), variantes));
                    actual = id;
                }
                if (!lector.IsDBNull(3)) variantes.Add(new VarianteDto(
                    lector.GetUInt64(3), lector.GetString(4), lector.GetString(5)));
            }
        }
        var planes = new List<PlanDto>();
        await using (var comando = conexion.CreateCommand())
        {
            comando.CommandText = """
                SELECT p.id, p.codigo, p.nombre, e.numero_etapa, e.meses_desde_compra, e.nombre
                FROM planes_mantenimiento p
                LEFT JOIN etapas_mantenimiento e ON e.plan_id=p.id
                WHERE p.activo=TRUE ORDER BY p.id, e.numero_etapa;
                """;
            await using var lector = await comando.ExecuteReaderAsync(ct);
            ulong actual = 0;
            List<EtapaDto> etapas = [];
            while (await lector.ReadAsync(ct))
            {
                var id = lector.GetUInt64(0);
                if (id != actual)
                {
                    etapas = [];
                    planes.Add(new PlanDto(id, lector.GetString(1), lector.GetString(2), etapas));
                    actual = id;
                }
                if (!lector.IsDBNull(3)) etapas.Add(new EtapaDto(
                    lector.GetInt32(3), lector.GetInt32(4), lector.GetString(5)));
            }
        }
        return new CatalogoRegistroDto(modelos, planes);
    }
}

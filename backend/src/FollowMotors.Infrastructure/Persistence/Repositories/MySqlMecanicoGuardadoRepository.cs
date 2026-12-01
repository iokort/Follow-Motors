using FollowMotors.Application.Abstractions;
using FollowMotors.Application.Common.Validacion;
using FollowMotors.Application.Features.Registro;
using MySqlConnector;
using static FollowMotors.Infrastructure.Persistence.Repositories.MySqlComandos;
namespace FollowMotors.Infrastructure.Persistence.Repositories;
public sealed class MySqlMecanicoGuardadoRepository(string cadenaConexion) : IGuardadoMecanico
{
    private static string Id(Guid id)
    {
        return id.ToString("D");
    }
    public async Task<Guid> CrearMecanicoAsync(Guid actor,string nombre,string correo,string hash,CancellationToken ct)
    {
        await using var cn=new MySqlConnection(cadenaConexion); await cn.OpenAsync(ct);
        await using var trx=await cn.BeginTransactionAsync(ct);var id=Guid.NewGuid();
        if(await Escalar(cn,trx,ct,"SELECT codigo FROM roles WHERE codigo='MECANICO' AND activo=TRUE FOR UPDATE;") is null)throw new ExcepcionValidacion("Falta el rol MECANICO activo.");
        if(await Escalar(cn,trx,ct,"SELECT id FROM usuarios WHERE correo=@correo;",("@correo",correo)) is not null)throw new ConflictoRegistroException("Ya existe una cuenta con ese correo.");
        try { await Ejecutar(cn,trx,ct,"INSERT INTO usuarios(id,nombre,correo,hash_password,activo) VALUES(@id,@nombre,@correo,@hash,TRUE);",("@id",Id(id)),("@nombre",nombre),("@correo",correo),("@hash",hash)); }
        catch(MySqlException ex) when(ex.Number==1062){throw new ConflictoRegistroException("Ya existe una cuenta con ese correo.");}
        await Ejecutar(cn,trx,ct,"INSERT INTO usuarios_roles(usuario_id,rol_codigo) VALUES(@id,'MECANICO');",("@id",Id(id)));
        await Auditar(cn,trx,actor,"MECANICO_CREADO","usuarios",id,new { nombre,correo },ct);await trx.CommitAsync(ct);return id;
    }
}

using System.Text;
using FollowMotors.Application.Features.Autenticacion.Commands.CrearGerenteInicial;
using MediatR;

namespace FollowMotors.Api.Inicializacion;

// La consola pide los datos; toda la validacion y escritura ocurre en Application/Repository.
public static class CreadorGerenteInicial
{
    public static async Task EjecutarAsync(IServiceProvider proveedor, string correo,string rol="GERENTE")
    {
        Console.Write($"Nombre ({rol}): ");
        var nombre = Console.ReadLine() ?? string.Empty;
        Console.Write("Contraseña (no se mostrará): ");
        var contrasena = LeerContrasenaOculta();
        Console.WriteLine();

        using var alcance = proveedor.CreateScope();
        var mediador = alcance.ServiceProvider.GetRequiredService<ISender>();
        await mediador.Send(new CrearGerenteInicialCommand(nombre, correo, contrasena, rol));
        Console.WriteLine($"Cuenta inicial creada y vinculada al rol {rol}.");
    }

    private static string LeerContrasenaOculta()
    {
        var resultado = new StringBuilder();
        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Enter) break;
            if (tecla.Key == ConsoleKey.Backspace && resultado.Length > 0)
                resultado.Length--;
            else if (!char.IsControl(tecla.KeyChar) && resultado.Length < 256)
                resultado.Append(tecla.KeyChar);
        }
        return resultado.ToString();
    }
}

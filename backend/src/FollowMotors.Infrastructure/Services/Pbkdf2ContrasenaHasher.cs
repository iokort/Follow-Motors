using System.Globalization;
using System.Security.Cryptography;
using FollowMotors.Application.Abstractions;

namespace FollowMotors.Infrastructure.Services;

public sealed class Pbkdf2ContrasenaHasher : IContrasenaHasher
{
    private const int Iteraciones = 210_000;
    private const int LongitudHash = 32;

    public string GenerarHash(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, LongitudHash);
        return $"pbkdf2-sha256:{Iteraciones}:{Convert.ToBase64String(sal)}:{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string contrasena, string hashAlmacenado)
    {
        try
        {
            var partes = hashAlmacenado.Split(':');
            if (partes.Length != 4 || partes[0] != "pbkdf2-sha256" ||
                !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture,
                    out var iteraciones) || iteraciones < 100_000 || iteraciones > 2_000_000)
                return false;

            var sal = Convert.FromBase64String(partes[2]);
            var hashEsperado = Convert.FromBase64String(partes[3]);
            if (sal.Length != 16 || hashEsperado.Length != LongitudHash)
                return false;

            var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                contrasena, sal, iteraciones, HashAlgorithmName.SHA256, hashEsperado.Length);
            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
        }
        catch (FormatException) { return false; }
    }
}

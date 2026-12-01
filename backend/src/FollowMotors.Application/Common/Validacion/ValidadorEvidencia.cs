namespace FollowMotors.Application.Common.Validacion;
public static class ValidadorEvidencia
{
    public const int MaxBytes = 512 * 1024;
    public static bool EsValida(string? foto)
    {
        if (foto is null) return true;
        const string jpeg="data:image/jpeg;base64,"; const string png="data:image/png;base64,";
        var esJpeg=foto.StartsWith(jpeg,StringComparison.Ordinal);
        if(!esJpeg&&!foto.StartsWith(png,StringComparison.Ordinal)) return false;
        var datos=foto[(esJpeg?jpeg.Length:png.Length)..];
        if(datos.Length>4*((MaxBytes+2)/3)) return false;
        try { var bytes=Convert.FromBase64String(datos);
            return bytes.Length<=MaxBytes && (esJpeg ? bytes.Length>=3&&bytes[0]==255&&bytes[1]==216&&bytes[2]==255 : bytes.Length>=8&&bytes.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}));
        } catch(FormatException) { return false; }
    }
}

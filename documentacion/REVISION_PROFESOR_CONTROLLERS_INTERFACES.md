# Correccion de la revision del profesor — Login Follow Motors

## Que se detecto en el ZIP recibido

El archivo `AuthController.cs` original **no tenia consultas SQL ni comprobaciones de contrasena**. Sin embargo, hacia varias tareas de autenticacion HTTP ademas de responder a peticiones:

- `ObtenerTokenCsrf`: obtenia y empaquetaba el token antifalsificacion.
- `IniciarSesion`: invocaba Mediator, construia los *claims* de usuario e iniciaba la cookie.
- `ObtenerSesion`: extraia los campos, roles y permisos desde `ClaimsPrincipal`.
- `CerrarSesion`: cerraba la cookie directamente.

Los *claims*, cookies y tokens son **logica tecnica del protocolo**, no reglas de negocio. Aun asi, para cumplir la observacion didactica del profesor, los separamos del Controller.

## Que archivos se modificaron

| Archivo | Cambio |
|---|---|
| `backend/src/FollowMotors.Api/Controllers/AuthController.cs` | Ahora cada accion delega en el servicio HTTP y solo devuelve `Ok(...)` o `NoContent()`. Ninguna accion tiene mas de dos instrucciones ejecutables. |
| `backend/src/FollowMotors.Api/Autenticacion/ServicioSesionHttp.cs` | NUEVO: concentra la parte tecnica de CSRF, cookie, generacion del principal, lectura de claims y cierre de sesion. Invoca `ISender` (MediatR) para el login. |
| `backend/src/FollowMotors.Api/Program.cs` | Registra la nueva dependencia `ServicioSesionHttp` como `Scoped`. Conserva la configuracion de autenticacion, antifalsificacion, validaciones y la conexion existente. |

No se cambio `IniciarSesionCommand`, `IniciarSesionValidator`, `IniciarSesionHandler`, `IUsuarioRepository` ni `MySqlUsuarioRepository`, porque sus responsabilidades ya estaban separadas correctamente. Tampoco se cambio el esquema V4 ni los archivos Angular.

## Ejemplo despues de corregir

```csharp
[HttpGet("sesion")]
[Authorize]
public ActionResult<ResultadoLogin> ObtenerSesion() =>
    Ok(sesiones.ObtenerSesion(User));
```

La ruta y la respuesta HTTP permanecen en el Controller. La interpretacion tecnica de `User` vive en `ServicioSesionHttp`.

```csharp
[HttpPost("login")]
[AllowAnonymous]
[EnableRateLimiting("inicio-sesion")]
public async Task<ActionResult<ResultadoLogin>> IniciarSesion(
    [FromBody] IniciarSesionCommand comando, CancellationToken cancellationToken) =>
    Ok(await sesiones.IniciarSesionAsync(HttpContext, comando, cancellationToken));
```

La validacion de campos y la verificacion de contrasena siguen en el pipeline y el Handler, no en Controller ni en el servicio HTTP.

## Sobre la letra I

Lo que probablemente menciono el profesor es **la convencion de interfaces en C#**: una interfaz empieza con la letra `I` mayuscula.

- `IUsuarioRepository` es el **contrato** (Application/Abstractions). Define `ObtenerPorCorreoAsync(...)` pero no sabe como acceder a MySQL.
- `MySqlUsuarioRepository` es la **implementacion** (Infrastructure/Persistence/Repositories). Ejecuta SQL parametrizado contra las tablas de MySQL V4 y cumple el contrato `IUsuarioRepository`.
- `IContrasenaHasher` es otro contrato; `Pbkdf2ContrasenaHasher` su implementacion.

En `Program.cs`, la inyeccion de dependencias registra la relacion:

```csharp
builder.Services.AddScoped<IUsuarioRepository>(proveedor =>
    new MySqlUsuarioRepository(/* cadena de conexion configurada */));
```

No se "elimina una I de la base de datos". Se usa `I` en el nombre de la **interfaz**, mientras la clase concreta no lleva esa `I`. Esto permite reemplazar MySQL por un repositorio falso en pruebas sin cambiar el Handler.

## Flujo corregido

`Angular -> AuthController -> ServicioSesionHttp -> ISender/MediatR -> Validator -> IniciarSesionHandler -> IUsuarioRepository -> MySqlUsuarioRepository -> MySQL V4`

En el regreso: `Handler -> ResultadoLogin -> ServicioSesionHttp (cookie segura) -> AuthController (Ok) -> Angular`.

`ValidarSesionCookie` sigue consultando la cuenta mediante `IUsuarioRepository` para detectar desactivaciones o cambios de permisos; no consulta MySQL directamente.

## Por que no hay una interfaz I para ServicioSesionHttp

`ServicioSesionHttp` es un detalle concreto de **la capa API** y no una dependencia de la logica de negocio. No hay una segunda implementacion requerida. Agregarle una interfaz solo para aumentar el numero de archivos no mejoraria SOLID. El Handler si depende de abstracciones, porque debe poderse probar sin MySQL.

## Instrucciones para aplicar los cambios

1. Realiza un respaldo de tu carpeta actual `FollowMotors_V4_Integrado`.
2. Sustituye la carpeta existente por la carpeta de proyecto que acompana este documento, o copia solo los tres archivos indicados.
3. No vuelvas a ejecutar `INSTALAR_TODO.sql`: tu base `follow_motors_v4_dev` ya esta instalada.
4. Desde la carpeta raiz del proyecto:

```powershell
dotnet restore backend/src/FollowMotors.Api
dotnet build backend/src/FollowMotors.Api
dotnet run --project backend/src/FollowMotors.Api --launch-profile http
```

5. En una segunda terminal:

```powershell
cd frontend
npm install
npm start
```

6. Prueba en `http://localhost:4200/login` la misma cuenta de gerente: iniciar sesion, visitar `/inicio`, recargar la pagina y cerrar sesion.
7. Opcional: usa `dotnet run --project backend/tests/FollowMotors.UnitTests` para ejecutar las pruebas del Handler con repositorio falso.

## Comprobaciones de seguridad conservadas

- Los permisos y la contrasena se verifican en el servidor; no en Angular.
- La cookie sigue configurada `HttpOnly`, `SameSite` y `SecurePolicy` acorde al entorno.
- La proteccion CSRF para operaciones de escritura sigue en el pipeline.
- El rate limit se mantiene en `POST /api/auth/login`.
- Los datos sensibles de conexion permanecen en user-secrets; no se copian dentro del ZIP.
- El repositorio sigue parametrizando los valores SQL.

## Alcance y limite de la validacion

Se verifico por inspeccion de los archivos que el Controller delega, los contratos siguen utilizados, las rutas se conservan y el nuevo servicio esta registrado en DI. **No se pudo ejecutar `dotnet build` en el entorno de preparacion porque el SDK de .NET no esta instalado**; tu equipo debe confirmar el resultado de compilacion y las pruebas con MySQL real.

# Follow Motors — Registrar cliente y motocicleta CFMOTO

**Base:** `Login.V2.zip` (no se reemplazo ni reescribio el Login).  
**Referencia de interfaz:** `Registro_Cliente_Moto_Follow_Motors.zip`, especialmente `gerente/registrar-unidad.html`, sus estilos y `Fotos/Modelo-motos`.

## 1. Comportamiento del modulo

Dos opciones de entrada en `/registro`:

1. **Cliente nuevo:** nombre, apellidos, telefono, correo, datos de la **primera motocicleta**, y cuenta opcional. No se ejecuta ninguna insercion hasta que todos los datos necesarios estan presentes. Si falla cualquier escritura se hace `ROLLBACK` y no queda el cliente suelto.
2. **Cliente existente:** buscar por `FM-0001`, `1` o por correo exacto (sin distinguir mayusculas/minusculas); elegir una coincidencia **de manera explicita**; registrar otra moto con VIN unico sin duplicar ni editar la ficha de cliente existente. Correos compartidos pueden producir varias coincidencias.

Una ficha `clientes` **no implica** una cuenta `usuarios`. Si el usuario que registra tiene el permiso `usuarios.crear`, para un cliente nuevo puede marcar "Crear cuenta" e introducir una contrasena >= 12 caracteres. La API calcula un hash PBKDF2 con sal y crea `usuarios`, `usuarios_roles (CLIENTE)` y `clientes.usuario_id` en la misma transaccion. Si no se marca, solo se crea ficha y moto. No se muestran hashes ni se conservan contrasenas en la respuesta.

Se conservan el flujo numerado, las dos columnas, el selector de cliente, VIN, fecha, modelo, vista previa de foto grande, tarjetas miniatura y colores. Se extrajeron **50 fotografias** del ZIP de referencia y se guardaron como WebP en `frontend/public/images/motos`.

**Importante:** las imagenes son referencias de presentacion. El catalogo de modelos, variantes y planes proviene exclusivamente de MySQL. Un modelo que no exista o este inactivo en MySQL **no puede guardarse**. Si necesitas poblarlo, revisa primero el SQL opcional.

## 2. Compatibilidad con MySQL V4

La V4 pulida ofrece **dos caminos incompatibles entre si**:

- **Base nueva vacia:** `database/sql/INSTALAR_TODO.sql` ya crea `clientes.numero_cliente` y su indice unico. **NO** ejecutes despues la migracion 10.
- **Base V4 con datos anteriores:** no ejecutes el instalador. Realiza un respaldo y ejecuta `database/sql/10_numero_cliente_migracion.sql` **una sola vez y solo si `clientes.numero_cliente` no existe**. No altera IDs UUID ni las relaciones.

Comprobacion previa en MySQL Workbench:

```sql
SHOW COLUMNS FROM clientes LIKE 'numero_cliente';
```

Consulta segura: `database/sql/13_diagnostico_seguro_v4.sql` (solo SELECT). El catalogo de 24 modelos y 50 fotografias es de referencia: `11_catalogo_fotos_opcional.sql` requiere validacion con la agencia, nunca se aplica automaticamente.

No vuelvas a ejecutar `INSTALAR_TODO.sql` en una base que ya tiene datos. No borres las tablas. El codigo de cliente visible se construye desde `clientes.numero_cliente` (`FM-` + 4 digitos minimo) y nunca se usa como clave foranea: las relaciones siguen utilizando UUID.

### Reglas

- Una moto solo se registra con un cliente: historial_propietarios enlaza ambos.
- VIN/NIV normalizado en mayusculas; existe `UNIQUE uq_motocicletas_vin` para cubrir carreras entre solicitudes.
- Marca unica: CFMOTO. No hay campo para registrar otras marcas en el portal de motos.
- En formulario, procedencia `PRINCIPAL` / `OTRA_AGENCIA`. La BD V4 antigua exige `FOLLOW_MOTORS` / `OTRA_AGENCIA`; la conversion tecnica se encuentra **solo en Infrastructure**. El texto visible nunca presenta Follow Motors como fabricante/vendedor.
- Garantia inicial: principal `VIGENTE` (estado provisional en el alta, no una validacion de servicios/plazo); otra agencia CFMOTO `PENDIENTE_REVISION`. El calculo de vencimiento definitivo/atrasos sigue pendiente de especificacion en el futuro modulo de garantia.
- Etapas de mantenimiento 3, 6 y 12 meses desde compra. Km informativo. **No se inventan servicios cumplidos ni se marcan aprobaciones.**

## 3. Arquitectura y responsabilidad de cada archivo

| Capa | Archivo o carpeta | Responsabilidad |
| --- | --- | --- |
| `Domain` | `Registro/ReglasMotocicleta.cs` | Vin, garantia inicial y fechas calendario (sin dependencias tecnicas). |
| `Application` | `Abstractions/IConsultaRegistro.cs` | Contrato de busqueda de clientes, catalogos, VIN y cuentas. |
| `Application` | `Abstractions/IGuardadoRegistro.cs` | Contrato para guardar de forma atomica. |
| `Application` | `Features/Registro/Queries/BuscarClientes` | Query + Validator + Handler de busqueda. |
| `Application` | `Features/Registro/Queries/ObtenerCatalogo` | Query + Handler de catalogos. |
| `Application` | `Features/Registro/Commands/RegistrarClienteMoto` | Command, Validator, Handler; reglas y orquestacion. |
| `Application` | `Features/Registro/Modelos` | DTO del caso de uso, no SQL. |
| `Infrastructure` | `Persistence/Repositories/MySqlRegistroConsultasRepository.cs` | SELECT parametrizados. |
| `Infrastructure` | `Persistence/Repositories/MySqlRegistroGuardadoRepository.cs` | INSERT y transaccion (`COMMIT`/`ROLLBACK`), auditando alta. |
| `Api` | `Controllers/RegistroClienteMotoController.cs` | Rutas protegidas y delegacion. |
| `Api` | `Registro/ServicioRegistroHttp.cs` | Traduce la cookie autenticada al Command. |
| `Api` | `Registro/ConfiguracionRegistro.cs` | Inyeccion de dependencias, validadores del modulo. |
| `Frontend` | `features/registro/vistas` | HTML, CSS y componente Angular minimo. |
| `Frontend` | `features/registro/modelos-vista` | Estado/acciones MVVM; sin HTTP ni SQL directo. |
| `Frontend` | `features/registro/servicios` | Unico servicio HTTP del modulo. |
| `Frontend` | `features/registro/modelos` | Contratos TypeScript con la API. |
| `Frontend` | `features/registro/datos` | Referencias de fotos del ZIP. |
| `Frontend` | `features/registro/utilidades` | Suma correcta de meses calendario. |
| `database/sql/10-11` | Migracion y catalogo opcional | Nunca se ejecutan desde Controller o Handler. |

El proyecto **no incluye** `bin`, `obj`, `node_modules`, `dist`, `.angular`, ni otros archivos generados. Se deben excluir del control de versiones y ZIP final. 

## 4. Flujo del registro

```text
RegistroComponent (View)
  -> RegistroViewModel (estado y validacion visual)
  -> RegistroApiService (GET/POST JSON y CSRF con cookie)
  -> RegistroClienteMotoController (permiso clientes.registrar + motocicletas.registrar)
  -> ServicioRegistroHttp (identifica al actor desde cookie, no desde el navegador)
  -> MediatR -> Validacion -> RegistrarClienteMotoHandler
  -> IConsultaRegistro (modelo, variante, plan, cliente existente, VIN)
  -> IGuardadoRegistro (datos ya validados)
  -> MySqlRegistroGuardadoRepository (UNA transaccion):
     usuarios (opcional) -> usuarios_roles (opcional) -> clientes (solo nuevo)
     -> motocicletas -> historial_propietarios -> garantias -> auditoria -> COMMIT
```

Si alguna insercion falla, se hace rollback de toda la operacion. El Handler nunca abre una conexion ni escribe SQL. La API valida permisos aun si alguien intenta saltarse el menu.

### Endpoints nuevos

- `GET /api/registro/clientes?termino=FM-0001`
- `GET /api/registro/clientes?termino=cliente@correo.com`
- `GET /api/registro/catalogo`
- `POST /api/registro` con cookie y cabecera `X-CSRF-TOKEN`.

El Login (`/api/auth/*`) no cambia.

## 5. Ejecutar y depurar

Colocate dentro de la carpeta `FollowMotors_V4_Integrado`.

**Backend** (requiere SDK .NET 10, MySQL 8 y que ya se haya configurado `ConnectionStrings:FollowMotors` en `user-secrets` del Login original):

```powershell
dotnet restore .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

**Frontend** (segunda terminal):

```powershell
cd .\frontend
npm ci
npm start
```

Abre `http://localhost:4200/login`, inicia sesion con el gerente de tu base (no hay credenciales publicas por defecto), entra a "Inicio" y luego "Registrar cliente / motocicleta CFMOTO". La ruta `/registro` exige ambos permisos de registro; el checkbox de nueva cuenta tambien necesita `usuarios.crear`.

### Casos que debes probar en tu computadora

1. Alta cliente + primera moto: revisar `clientes`, `motocicletas`, `historial_propietarios`, `garantias`, `auditoria`.
2. Buscar `FM-0001` y correo; si el correo se comparte deben aparecer varias fichas para seleccionar.
3. Agregar segunda moto a mismo cliente: **no se crea una segunda ficha**.
4. VIN repetido: HTTP 409 y ninguna insercion adicional.
5. Fallo a proposito en el ultimo paso de la transaccion (en entorno de prueba): debe hacer rollback de cliente, cuenta y moto. **No simularlo en datos reales de produccion.**
6. Login sigue funcionando y la cuenta nueva del cliente puede iniciar sesion si se creo con permiso.
7. Probar sin permiso: HTTP 403; ruta Angular no accesible.
8. Cambiar variante y foto, revisar coincidencia y fecha de compra que no sea futura.
9. Inspeccionar JSON en F12 / Network. No debe incluir `actorId`, `hash_password` ni `id` de un cliente no seleccionado.

Pruebas de codigo sin MySQL:

```powershell
dotnet run --project .\backend\tests\FollowMotors.UnitTests\FollowMotors.UnitTests.csproj
```

**Limitacion de V4 pulida:** se ejecutaron pruebas de fechas, catalogo y 50 fotos (`cd frontend; npm test`) y la verificacion de arquitectura. No se pudo compilar .NET o Angular ni probar contra MySQL desde este entorno. Los tests unitarios C# fueron ampliados pero requieren ejecutarse en tu equipo. No se afirma funcionamiento en produccion sin esas comprobaciones.

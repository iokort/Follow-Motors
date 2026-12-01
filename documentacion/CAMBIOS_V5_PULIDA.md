# Follow Motors V5 Pulida — panel del cliente y registro

## 1. Alcance y decisiones

Base de código: FollowMotors_V4_Pulida(1).zip. Referencia visual: V.5 Final(6).zip, específicamente `cliente/cliente.html`, `cliente/cliente.css`, `cliente/cliente.js`, `gerente/registrar-unidad.html` y las reglas de `brand-follow-motors.css` (tema blanco y azul). No se copia el uso de localStorage ni el JS de V.5.

- Login único; usuario con solo rol CLIENTE entra a `/cliente`. El personal conserva `/inicio`. Una cuenta con varios roles conserva el inicio de personal y, si tiene permisos, el enlace Mis motocicletas.
- Panel con número FM, nombre, foto correspondiente al modelo/variante (logo de respaldo si no hay foto exacta), VIN, fecha de compra, procedencia, garantía, servicio siguiente, fecha, días restantes/atraso, plan completo, historial aprobado con fecha y kilómetros, actualización de datos y cierre de sesión.
- Los servicios obligatorios conservan la regla V4: 3, 6 y 12 meses desde compra. Los atrasos se muestran sin invalidar garantía automáticamente. No se inventan servicios aprobados, ni se crea la pantalla de modificación de kilometraje que V.5 ya tenía desactivada.
- Registro con flujo numerado, campos agrupados, cliente nuevo/existente, selector de modelo y galería de colores a la derecha (en móvil debajo), vista previa y confirmación. El gerente tiene marcada inicialmente la opción de crear cuenta para un cliente nuevo; puede desmarcarla.
- Cliente existente: buscar por correo de contacto o FM, seleccionar ficha y habilitar cuenta si todavía no tiene una. No requiere una nueva moto. El correo de acceso puede ser diferente al correo de contacto, pero debe ser único y pertenecer al cliente. No se cambia una cuenta existente.
- El registro no importa ni aprueba servicios anteriores desde el formulario como hacía el prototipo V.5. Los trabajos deben quedar aprobados mediante un futuro módulo de servicios. No se agregaron agenda, recuperación de contraseña, notificaciones reales ni animación de bienvenida.
- No se migran datos de localStorage. No hay cuentas demo, contraseñas ni servicios falsos. No se cambió el esquema SQL de V4 ni la configuración de conexión.

## 2. Flujo y responsabilidades

### Login
`frontend/src/app/features/autenticacion/login/login.viewmodel.ts` → `core/services/autenticacion-api.service.ts` → `POST /api/auth/login` → `AuthController` → `ServicioSesionHttp` → `IniciarSesionCommand` → Validator y Handler → repositorio de usuarios y MySQL. La cookie HttpOnly se conserva. `core/services/ruta-sesion.ts` selecciona la pantalla según rol, con guards y políticas de la API independientes.

### Consulta del cliente (CQRS Query)
`frontend/src/app/features/cliente/vistas/panel-cliente.component.*` (View) → `modelos-vista/panel-cliente.viewmodel.ts` (estado y presentación) → `servicios/panel-cliente-api.service.ts` (HTTP) → `GET /api/cliente/panel` → `ClienteController` → `ObtenerPanelQuery` → `ObtenerPanelHandler` → `IConsultaPanelCliente` → `MySqlPanelClienteConsultasRepository`.

El backend toma el UUID de usuario de la cookie autenticada, no de un parámetro enviado por el navegador. El repositorio usa `clientes.usuario_id`, ficha activa, `historial_propietarios.fecha_fin IS NULL` y moto activa; los trabajos visibles son APROBADOS. Lee perfil, motos, etapas e historial en una misma transacción de lectura. Domain conserva el cálculo de vencimientos y las reglas de seguimiento. Application prepara el DTO; Angular no recalcula reglas de negocio ni cambia la garantía. Se requiere rol CLIENTE y permisos de motocicletas, trabajos y garantías.

### Habilitación de cuenta existente (CQRS Command)
`RegistroViewModel` → `RegistroApiService` → `POST /api/registro/clientes/{clienteId}/cuenta` → `RegistroClienteMotoController` → `ServicioRegistroHttp` → `ActivarCuentaClienteCommand` → Validator → Handler → `IGuardadoCuentaCliente` → `MySqlRegistroGuardadoRepository`. Requiere permisos de registro y usuarios.crear. El Handler normaliza correo y hashea contraseña; la transacción bloquea la ficha, verifica que no tenga cuenta, crea usuario y rol CLIENTE, vincula ficha y registra auditoría sin contraseña. Se revierte todo en caso de error. La restricción única del correo evita duplicidades. No crea otra ficha ni motocicleta.

### Registro cliente y moto
Conserva el Command, Validator, Handler, interfaces y transacción de V4. Las referencias fotográficas son visuales; el ID válido de modelo/variante y plan proviene del catálogo MySQL. No se introduce una segunda arquitectura ni se añade un UnitOfWork genérico sin necesidad: la persistencia V4 ya delimita las transacciones.

## 3. Probar en Windows

1. Descomprime y abre la raíz del proyecto. Si ya tienes la BD V4, haz copia de seguridad, usa la misma cadena y **no ejecutes INSTALAR_TODO.sql sobre datos existentes**. Verifica con `database/sql/13_diagnostico_seguro_v4.sql` si hace falta la migración 10 de la V4.
2. Configura la conexión en user-secrets del proyecto API si no está configurada. Sigue el README y la documentación V4 para una instalación nueva. El catálogo fotográfico opcional solo se importa tras comprobar modelos con la agencia.
3. Abre dos terminales PowerShell en la raíz:

```powershell
# Terminal 1
dotnet restore .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

```powershell
# Terminal 2
cd frontend
npm ci
npm test
npm run build
npm start
```

4. En `http://localhost:4200/login` entra como gerente. Abre Registrar cliente / moto. Selecciona cliente nuevo; captura datos, crea contraseña de 12–128 caracteres, elige moto y variante activa, fecha y procedencia; guarda. Anota número FM y VIN, no la contraseña.
5. Cierra sesión y entra con el correo y contraseña del cliente. Debe abrir `/cliente`, mostrar la moto registrada, número FM, fechas y estado inicial de garantía. Con fecha de compra antigua aparecerán atrasos, pero no se modificará garantía.
6. Cierra sesión y crea un segundo cliente distinto. Verifica que el primero no vea sus motos. Con una cuenta CLIENTE abre `/registro` directamente: debe regresar al panel. Con el gerente sin rol CLIENTE abre `/cliente`: debe regresar a inicio; la API debe devolver 403 si se invoca directamente.
7. Como gerente, crea un cliente sin cuenta; vuelve a buscarlo por FM y habilita acceso. Verifica que sus motos existentes se vean al iniciar sesión y que intentar habilitar una cuenta ya vinculada no cree duplicados. Prueba un correo de acceso ya utilizado: debe devolver conflicto sin cambios parciales.
8. Si la base ya tiene trabajos APROBADOS, verifica que se muestren fecha y kilómetros y que solo ellos marquen la etapa realizada. Los PENDIENTES/RECHAZADOS no aparecen en historial. Si no existen, es normal que el historial esté vacío. No alteres estados manualmente en datos reales.

## 4. Pruebas y estado de la entrega

- `npm test`: 6/6 pruebas aprobadas (4 de V4 y 2 de roles/rutas).
- `python scripts/verificar_arquitectura.py`: aprobado (3 controllers, 7 handlers y filtros estáticos del panel).
- Nuevas pruebas C# de fechas, historial, garantía, identidad delegada y creación de cuenta por hash (no ejecutadas aquí): `dotnet run --project .\backend\tests\FollowMotors.UnitTests\FollowMotors.UnitTests.csproj`.
- No fue posible ejecutar `dotnet build`, `npm ci`, `ng build` ni pruebas de extremo a extremo: no hay SDK .NET ni MySQL y el registro npm no es accesible (EAI_AGAIN). Las comprobaciones estáticas no sustituyen una compilación ni prueban aislamiento real entre dos clientes; realiza las comprobaciones anteriores en tu entorno.

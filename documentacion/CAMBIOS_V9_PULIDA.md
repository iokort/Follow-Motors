# Follow Motors V9 Pulida

Base: FollowMotors_V8_Pulida.zip completo. No se modifica el login de cliente o gerente, ni se reconstruye el registro, calendario, garantía o catálogo. Se añaden evidencias, entrega y reportes mediante los mismos mecanismos CQRS, Mediator, IValidador, repositorios, políticas de autorización y MVVM.

## Actualización de una base existente

1. Detén backend y frontend. Exporta `follow_motors_v4_dev` (estructura y datos) con Workbench.
2. Si no se había ejecutado la actualización V7.1 y falta `citas.tipo_servicio`, ejecuta `16_actualizar_v7_1.sql`. Si ya existen citas visibles en V8, normalmente ya está aplicada.
3. Abre y ejecuta completo `database/sql/18_actualizar_v9.sql`. Agrega tres columnas a trabajos si no existen: `evidencia_foto`, `entregada_utc`, `entregada_por`. No borra ni recrea tablas. Verifica también los permisos de reportes de gerente y director; deben existir ambos roles activos con `reportes.ver` (ya están en el catálogo base).
4. No ejecutes `INSTALAR_TODO.sql` sobre tu base existente. Las citas y los trabajos anteriores conservan su información; la entrega histórica y las fotografías antiguas quedan sin registro, no se inventan.

## Ejecución desde la raíz (PowerShell)

El ZIP no tiene una carpeta contenedora adicional. La raíz debe mostrar `backend`, `frontend`, `database` y `documentacion`.

```powershell
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

En otra terminal:

```powershell
cd frontend
npm ci
npm test
npm run build
npm start
```

Abre http://localhost:4200/login. Se conserva el UserSecretsId del proyecto original; si la conexión no está configurada, utiliza los comandos de README.md y tus credenciales locales.

## Cita futura, trabajo y entrega

V8 ocultaba la acción de completar si la fecha de la cita era posterior al día de la agencia (America/Mexico_City). V9 permite abrir el formulario de una cita confirmada futura, pero bloquea el envío hasta el día de la cita. Si el cliente llega antes, el gerente debe reprogramar y confirmar la cita; no se permiten fechas de trabajo ficticias.

1. Gerente: agendar y confirmar una cita para el día correspondiente.
2. Mecánico: Mi agenda de taller → Completar servicio. Capturar fecha, kilometraje y descripción del trabajo. Adjuntar, opcionalmente, una fotografía JPG o PNG de hasta 512 KiB. El servidor verifica tamaño, formato base64 y firma de imagen; no analiza el contenido de la fotografía. La evidencia se guarda en MySQL, no en el navegador. No fotografiar documentos personales.
3. Mecánico: Completar y enviar a revisión. Se crea/actualiza un trabajo PENDIENTE. La garantía no avanza aún.
4. Gerente: Validar trabajos → Revisar y validar. Puede leer la descripción y ver la evidencia. Devuelve con motivo o aprueba. Si hubo atraso, se mantiene la justificación de tolerancia de V8. La aprobación comprueba que fecha, kilometraje, descripción y hash de evidencia coincidan con la versión revisada.
5. Mecánico responsable: después de aprobarse la cita, Marcar entregada → Confirmar entrega. Registra fecha UTC y actor, y no permite duplicar ni entregar trabajo de otro mecánico. No modifica la aprobación ni la garantía.
6. El gerente observa el estado de entrega en Agenda de Taller; el gerente y cliente lo consultan también en el historial aprobado de la unidad. Los trabajos generales sin cita conservan el flujo existente y no tienen entrega automática.

Las fotos se consultan por un endpoint separado. El mecánico solo puede obtener las suyas; el gerente con permisos de validación puede consultar las evidencias. No se envían fotos al portal cliente ni a los reportes. La agenda sigue compartida; no se asignan automáticamente citas individuales a los mecánicos.

## Reportes

- `/mis-estadisticas`: mecánico. La API usa exclusivamente su identificador de sesión; no acepta elegir otro técnico.
- `/estadisticas`: gerente con `reportes.ver`. Inventario histórico y activo por modelo, altas de motos/clientes, citas por estado, garantías, actividad del equipo y perfiles.
- `/director`: director con `reportes.ver`. Mismo conjunto de estadísticas de supervisión, con acceso de lectura y consulta por perfil (mecánicos, gerentes, clientes y directores).

Periodo: semana calendario (lunes a domingo), quincena (1–15 y 16–fin), mes calendario, año calendario. Selecciona una fecha de referencia y Consultar. Se permite un intervalo de hasta 366 días. Actividad por fecha de realización del trabajo, con estado actual: PENDIENTE, APROBADO o RECHAZADO. Los contadores por tipo incluyen primer, segundo y tercer servicio, mantenimiento, reparación, consulta/revisión y general. Un trabajo reenviado cuenta una sola vez; los trabajos generales registrados directamente por el gerente se cuentan como GENERAL. Las entregas del resumen corresponden a trabajos realizados en el periodo, no a la fecha de entrega. No se atribuyen citas sin técnico a ningún mecánico. La gráfica usa días (semana, quincena, mes) o meses (año), incluyendo ceros.

Las altas se cuentan por fecha de registro y las citas globales por inicio local agendado. Las aprobaciones/devoluciones por gerente se calculan desde los eventos de auditoría del periodo. Los perfiles de clientes corresponden a la propiedad actual de las motocicletas (no reconstrucción histórica de propietarios). Los inventarios y garantías indican el estado actual y no se presentan como una fotografía histórica del periodo. Reportes es de consulta; no modifica datos ni permisos.

## Crear la primera cuenta de director

Solo por consola local, con el mismo hasher de contraseñas que el login. No se crea director desde el gerente ni mediante un endpoint público. El comando permite una única cuenta inicial de director; no reemplaza cuentas existentes. El nombre y la clave se capturan en la consola, la clave no se muestra.

```powershell
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http -- --crear-director director@followmotors.local
```

Usa un correo no registrado y una contraseña privada de al menos 12 caracteres. Luego inicia normalmente la API sin argumentos de inicialización y accede al login con los datos que registraste. La cuenta debe abrir `/director`. Si ya existe un director, el comando rechaza una segunda cuenta inicial. No se guardan contraseñas en este ZIP.

## Pruebas y limitaciones

En este entorno: 26 pruebas de frontend Node aprobadas (funciones puras), revisión sintáctica de TypeScript de 50 archivos y comprobación estática de 7 controllers y 22 handlers. SDK .NET no instalado, MySQL local no disponible, caché npm incompleta (npm ci --offline devolvió ENOTCACHED), por lo que no se ejecutó la compilación Angular con plantillas, la compilación C# ni las pruebas de integración. Se agregaron pruebas C# de entrega, evidencia y rango de reportes, aún pendientes de ejecutar.

Pruebas locales antes de usar datos reales: ejecutar npm test, npm run build, dotnet build, dotnet run --project backend/tests/FollowMotors.UnitTests; probar cita futura, trabajo con/sin fotografía, rechazo/reenvío, tolerancia, aprobación, entrega única, acceso de mecánico a sus estadísticas, bloqueo HTTP 403 al solicitar reportes generales con esa cuenta, y director/gerente con reportes reales. Probar cero registros y año bisiesto. Si falla una consulta, revisar la excepción del backend y el Action Output de MySQL, no reinstalar la BD.

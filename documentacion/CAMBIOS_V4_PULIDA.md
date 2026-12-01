# V4 Pulida — Auditoria y registro de cambios

## Objetivo y alcance

Version derivada **directamente** del ZIP V3. Conserva la pantalla original del login, las fotos, modelos visuales, navegacion lateral y las rutas de la API. No modifica los datos de ninguna base existente ni agrega modulos pendientes.

**No es una certificacion de 100 % libre de errores:** es una propuesta de codigo corregido que requiere compilacion y pruebas de integracion en el equipo con .NET 10, Angular 21 y MySQL 8.

## Cambios concretos

| Lugar | Cambio | Motivo |
|---|---|---|
| `database/sql/01_identidad_y_clientes.sql` | `numero_cliente` incluido en creacion de tabla | El instalador nuevo ya es compatible con INSERT/SELECT del registro |
| `database/sql/INSTALAR_TODO.sql` | Regenerado desde 00–05; incluye la columna | Evita que una base nueva requiera migracion adicional |
| `database/sql/13_diagnostico_seguro_v4.sql` | Diagnosticos solo SELECT | Verificar pre-requisitos en una base existente |
| `RegistrarClienteMotoValidator.cs` | Protecciones ante null en objetos/campos; fechas, correo, origen, contrasena | Error de negocio 400, no NRE 500 |
| `RegistrarClienteMotoHandler.cs` | Etapas exactas 1→3, 2→6, 3→12 | Evita que un plan con meses correctos pero orden incorrecto sea admitido |
| `MySqlRegistroGuardadoRepository.cs` | Recomprueba modelo, variante y plan dentro de transaccion (`FOR SHARE`) | Evita usar catalogos desactivados entre la consulta y el guardado |
| `Program.cs` | Respuestas 400 con campo `mensaje` para JSON/modelo invalido | Frontend puede presentar errores coherentes |
| `registro.viewmodel.ts` | `listo` coincide con la validacion visual real del formulario | No habilitar Guardar con datos incompletos o variantes invalidas |
| `fechas.ts` | Rechazo de fechas imposibles | Evita vencimientos visuales erroneos |
| `estructura.viewmodel.ts` | Estado del menu y logout fuera del Component | MVVM mas uniforme sin tocar servicios ni API |
| CSS de menu y registro | Aumento discreto de tipografia | Legibilidad sin reemplazar el diseño |
| `PruebasRegistro.cs` | Nuevos casos de nulos, fechas, agencias, etapas incorrectas y variantes | Mejor cobertura de los casos de uso |
| `frontend/tests/registro-utils.test.mjs` | 4 pruebas Node sin instalar Angular | Pruebas repetibles de fechas, modelos y fotos |

## Checklist arquitectonico

- [x] Controllers no incluyen reglas de negocio, DbContext ni consultas SQL (se conservaron sin cambios).
- [x] Handlers acceden al almacenamiento mediante `IConsultaRegistro` e `IGuardadoRegistro`, nunca directamente MySQL.
- [x] Validacion de Command mediante pipeline MediatR; las consultas tienen responsabilidades separadas.
- [x] Persistencia en Infrastructure con INSERT, auditoria y commit/rollback de una transaccion.
- [x] Datos del actor autenticado vienen de la cookie, no del JSON del navegador.
- [x] Roles y permisos existen en tablas separadas y se evalua autorizacion en backend.
- [x] Angular mantiene View, ViewModel, DTO y servicio HTTP; el menu tambien usa ViewModel.
- [x] Foto es referencia visual; IDs validos siempre provienen de MySQL.
- [x] El alta nueva no crea cliente sin su moto si la transaccion falla.
- [x] El script de instalacion de base NUEVA incluye el numero visible FM-.
- [x] Pruebas locales Node de fechas/catálogo/fotos: 4/4 pasaron.
- [ ] `dotnet build` y pruebas C# ejecutadas en un equipo con SDK .NET 10.
- [ ] `npm ci && npm run build` con acceso a paquetes de Angular.
- [ ] Pruebas HTTP, permisos/CSRF, rollback real y consultas MySQL en una base de prueba.
- [ ] Verificacion responsive con navegador real (movil, tableta, escritorio) y accesibilidad.
- [ ] Flujo de invitacion segura para que el cliente configure contrasena sin intervencion del empleado (no existe aun).
- [ ] Reglas especificas de caducidad final de garantia aprobadas por negocio (no inventar estados).

## Instalar en MySQL sin perder datos

**Base nueva vacia:** ejecuta `database/sql/INSTALAR_TODO.sql`. Si quieres cargar referencias visuales en el catalogo, verifica los nombres y ejecuta **opcionalmente** el SQL 11 despues. No ejecutes 10.

**Base existente con registros:** haz backup primero. En MySQL Workbench ejecuta:

```sql
SHOW COLUMNS FROM follow_motors_v4_dev.clientes LIKE 'numero_cliente';
```

Si hay resultado, **NO** ejecutes 10; si no hay, ejecuta `database/sql/10_numero_cliente_migracion.sql` una sola vez tras verificar el respaldo. Ejecuta despues `database/sql/13_diagnostico_seguro_v4.sql`. Nunca utilices `INSTALAR_TODO.sql` para migrar bases con datos.

## Comprobaciones recomendadas (en Windows)

En carpeta raiz del proyecto:

```powershell
# Dependencias y compilacion de API
dotnet restore .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
# Tests unitarios de reglas y validaciones
dotnet run --project .\backend\tests\FollowMotors.UnitTests\FollowMotors.UnitTests.csproj
# API
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

Otra terminal:

```powershell
cd .\frontend
npm ci
npm test
npm run build
npm start
```

Abrir `http://localhost:4200` y revisar: login, busqueda de clientes por FM-/correo, catálogo modelos, variantes, alta con cliente nuevo, segunda moto, VIN duplicado (409), falta de permisos (403), CSRF (400), fechas y mensajes de error. Revisar en DevTools que el POST a `/api/registro` no incluya ID del actor ni hash.

Para pruebas de rollback, **usar exclusivamente una base de prueba o copia**; nunca forzar fallos en la base productiva. Confirmar con `SELECT` que no queden usuarios/clientes/motos parcialmente creados.

## Decisiones preservadas por compatibilidad

- `PRINCIPAL` en HTTP y `FOLLOW_MOTORS` en ENUM legado, conversion solo en Infrastructure.
- `VIGENTE` es el estado inicial para procedencia principal, pero no demuestra que los servicios se realizaron ni que el plazo de garantia siga vigente. No se cambia esta regla sin definicion formal de negocio.
- El empleado con permiso `usuarios.crear` puede activar la opcion de crear cuenta con contrasena. La interfaz advierte que el cliente debe introducirla en privado. **Aun no existe invitacion/activacion independiente**, por lo que falta un control de seguridad de extremo a extremo.
- El requisito «no cliente sin moto» se mantiene en el flujo atomico de registro. Otros sistemas con acceso directo a MySQL podrian insertar clientes sin motos, porque esa invariante no la garantiza una FK de esa tabla.

## Archivos no modificados para evitar regresiones

Login V2, contratos HTTP del registro, roles y permisos, autenticacion por cookies, esquema de tablas existentes, imagenes/fotografias, rutas del router y modulos futuros.

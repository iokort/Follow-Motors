# Follow Motors V9.1 — revisión y limpieza

Base: `FollowMotors_V9_Pulida.zip`, sin reconstruir el proyecto. Objetivo: centrar la fotografía y reducir duplicación sin cambiar el contrato HTTP, las reglas del taller ni el esquema de producción. Se conservan los cuatro perfiles, las rutas, los datos y los scripts históricos.

## Cambios aplicados

| Área | Cambio | Motivo |
|---|---|---|
| Panel cliente | Centrado horizontal y vertical de `.unidad-imagen`, `object-fit:contain`, ancho máximo y `object-position:center` | Mostrar la fotografía completa y centrada, incluso al crecer el historial |
| Frontend | Unificación de familias, modelos y fotos en `shared/datos/catalogo-visual.ts` | Una fuente de referencia visual; `fotoUnidad()` se comparte entre cliente y gerente |
| Frontend | Traslado de fechas a `shared/utilidades/fechas.ts` | Evitar dependencia de la funcionalidad registro para obtener fechas |
| Frontend | `core/services/api-http.service.ts` sustituye `postventa-http.service.ts` y centraliza cookies, CSRF y transporte de todos los módulos | El servicio de cada módulo solo conoce sus endpoints; autenticación conserva el estado de sesión |
| Frontend | Retirada de `public/images/Fondo1.png` (sin referencias en código, configuración ni documentación V9) | Eliminar un recurso que no interviene en la aplicación |
| Application | `Common/SeguimientoMotocicleta.cs` | La proyección de servicios deja de pertenecer a un Handler; ambos handlers llaman al mismo componente |
| Application | `Common/FechaAgencia.cs` | Una zona horaria .NET para fechas de negocio y límites de reportes |
| Application | `Common/Validacion/ValidadorEvidencia.cs` | La comprobación del formato de una imagen recibida es validación de entrada, no regla del dominio de taller |
| Domain | `ReglasTrabajo.FechaTrabajoPermitida` | Regla pura que conserva la condición anterior: cita confirmada, fecha no anterior |
| Application | El Handler de completar trabajo normaliza la descripción | El repositorio guarda el dato preparado (la descripción auditada también queda normalizada) |
| Infrastructure | Consulta del panel reutiliza `MySqlComandos.Crear` y `Texto` | Eliminar duplicación de creación de comandos SQL y tratamiento de nulos |
| SQL | `10_numero_cliente_migracion.sql` ahora comprueba existencia antes de agregar la columna | Evitar un ALTER repetido en instalaciones antiguas; conserva sus UUID |
| Verificación | Comprobaciones de referencias entre proyectos, imports TS, transporte HTTP único y sincronización del instalador | Detectar desviaciones estructurales en futuras versiones |

No se alteraron los controladores, endpoints, DTO públicos ni las definiciones de tablas de 00–05. No se cambió el nombre de la base de datos, la cookie de sesión, UserSecretsId, las dependencias ni las contraseñas. No se cambió la lógica de 3/6/12 meses, las transiciones de citas y trabajos, el sistema de puntos o las estadísticas. No se ejecutaron modificaciones sobre MySQL. No se requiere una migración adicional desde una V9 correctamente instalada.

## Revisión por capa

- **Domain:** no tiene referencias a otros proyectos ni paquetes. Contiene reglas de motocicletas y citas/trabajos y la entidad Usuario. No contiene ASP.NET, MediatR ni MySqlConnector. Se extrajo la validación técnica de evidencia. Aún es un dominio sencillo, con varios estados representados por strings; no es una implementación completa de DDD y no se introdujeron agregados artificiales.
- **Application:** depende únicamente de Domain (más MediatR como biblioteca). Define contratos de repositorios, comandos, queries, DTO, validadores y handlers. `RegistrarClienteMotoHandler` organiza reglas y delega una escritura. `ObtenerPanelHandler` y `ObtenerDirectorioHandler` preparan la misma proyección sin llamarse entre sí. Los handlers de taller/edición son todavía delgados y algunas reglas de negocio dependientes del estado persistido están en repositorios.
- **Infrastructure:** depende de Application y Domain, y utiliza MySqlConnector. SQL parametrizado, transacciones y auditoría permanecen aquí. Ejemplos: `MySqlEtapasCita` verifica etapas previas y citas abiertas; `MySqlTallerGuardadoRepository` bloquea filas y comprueba estados antes de escribir; `MySqlClientesGuardadoRepository` verifica propietario y restricciones de edición. No conviene mover estas consultas fuera de la transacción sin un contrato transaccional adecuado, pues se abriría una ventana de concurrencia. Las reglas puras deben trasladarse gradualmente al dominio y las decisiones de casos de uso a Application. El repositorio de reportes realiza agregaciones SQL de lectura, razonable para CQRS.
- **API:** siete controladores delegan a ISender o a adaptadores HTTP. No hay SQL directo en controladores. El adaptador de sesión y registro traduce HTTP/claims, y Program configura DI, autorización, cookies, CSRF y middleware. Se mantienen los permisos en servidor, no solo los guards de Angular. La configuración usa cookies HttpOnly y CSRF, no JWT.
- **Frontend:** Angular standalone; vistas, ViewModels, servicios, modelos y utilidades. Los componentes se ocupan de la vista y el ciclo de vida; los ViewModels del estado, comandos de interfaz y presentación; los servicios de API de las rutas. Las plantillas aún tienen expresiones de presentación y varias son largas. No deben trasladarse decisiones autoritativas de garantía al navegador. La previsualización de fechas y los filtros no sustituyen las validaciones del servidor. Los datos comunes de catálogo y fecha se comparten. Los servicios de registro y panel utilizan el mismo transporte que el resto.
- **Base de datos:** instalador completo coincide con scripts 00 a 05. Las tablas, claves, roles, planes y auditoría se conservan. El catálogo visual no autoriza guardar una moto sin IDs válidos en MySQL. No se eliminan tablas `notificaciones_*` ni `decisiones_garantia`: aunque módulos de gestión estén pendientes, son parte del esquema y pueden contener datos. Los scripts de diagnóstico/pruebas/migración se conservan para instalaciones anteriores. El instalador es solo para una BD nueva y vacía. El catálogo opcional debe cargarse después de confirmar modelos/variantes.

### Evaluación honesta

| Criterio | Resultado |
|---|---|
| Dirección de dependencias Clean Architecture | Verificada estáticamente en los cuatro proyectos |
| CQRS y Mediator | Separación lógica de Commands y Queries, sin duplicar bases |
| Controllers delgados | 7 revisados; delegación HTTP, sin SQL directo |
| SOLID (SRP/DIP/ISP) | Mejora aplicada; falta separar casos de uso de taller de la persistencia transaccional y revisar responsabilidades de los servicios grandes |
| OCP/LSP | No se pueden certificar con revisión estática; requieren contratos y pruebas de sustitución |
| MVVM | Organización verificada; los ViewModels complejos y las plantillas extensas son candidatos a refactor incremental |
| Validación | Pipeline MediatR con IValidador<T> propio. No usa FluentValidation; no se añade una dependencia en esta limpieza |
| Integridad de datos y RBAC | Se conservan reglas, transacciones, claves, autorización por roles/permisos. Requieren prueba real de concurrencia y acceso negativo |

## Pruebas y límites

- 27/27 pruebas Node aprobadas (26 anteriores y 1 de fotografía exacta y fallback).
- 49 archivos TypeScript transpilan sin errores sintácticos con TypeScript global. Esto no comprueba tipos de Angular ni sus templates.
- `python scripts/verificar_arquitectura.py`: correcto; 7 controllers, 22 handlers, referencias de proyectos, imports y SQL sincronizado.
- Los casos C# de prueba de zona horaria y regla de fecha se agregaron a `PruebasPostventa.cs`, pero no se ejecutaron: falta SDK .NET.
- `npm ci --offline --ignore-scripts` falla con ENOTCACHED (`zod-to-json-schema`). Sin dependencias Angular no hay compilación integral ni prueba visual de navegador. MySQL no está disponible. No afirmar ausencia total de regresiones ni cumplimiento absoluto de SOLID sin estas pruebas.

Prueba local, desde la raíz del ZIP:

```powershell
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet run --project .\backend\tests\FollowMotors.UnitTests\FollowMotors.UnitTests.csproj
python .\scripts\verificar_arquitectura.py
```

En frontend: `npm ci`, `npm test`, `npm run build`. Después inicia API y Angular de manera habitual. Comprueba login de los cuatro roles, edición de clientes, registro de cita, cancelación/reprogramación, envío del mecánico, evidencia, devolución, aprobación, entrega y estadísticas. Con dos clientes verifica que cada uno vea solo sus motos. Verifica la foto con distintas alturas del historial y en móvil. No ejecuta nuevas migraciones si V9 funciona. Conserva copia de V9 y respaldo de MySQL antes de probar con datos reales.

## Recomendaciones, ordenadas

1. **Recepción e inicio del trabajo:** agregar recepción por gerente y registro de inicio/fin por mecánico, con autorización para llegadas anticipadas. La fecha de cita no debe confundirse con la fecha real; calcular tiempos a partir de eventos registrados. No implementado aquí.
2. **Pruebas reales de integración y seguridad:** usar MySQL de prueba, ejecutar los casos C#, pruebas HTTP de roles, pertenencia, dobles aprobaciones y dos citas concurrentes. Es el requisito para refactorizar transacciones con confianza.
3. **Separar orquestación del taller:** interfaz transaccional acotada para consultar estado bloqueado, aplicar reglas de Domain desde Application y persistir/confirmar atómicamente. No mover primero la validación a una consulta independiente.
4. **Garantías externas y decisiones administrativas:** permitir reconocer/no reconocer una garantía externa, justificar tolerancia y finalización; no equiparar el tercer servicio con finalización automática.
5. **Administración de personal:** habilitar/deshabilitar cuentas, restablecer contraseñas y asignar citas a mecánicos. El director conserva supervisión; revisar permisos mínimos y auditoría.
6. **Notificaciones e indicadores operativos:** avisos reales y trazables; optimizar reportes (agregación/paginación en backend si crecen), índices verificados mediante EXPLAIN y respaldos comprobados. No eliminar historial para reducir tamaño.
7. **FluentValidation (si es requisito del profesor):** migrar el pipeline en una versión dedicada con las mismas reglas y pruebas. El mecanismo propio actual ya valida; no conviene mantener dos validadores paralelos.

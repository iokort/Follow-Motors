# Cambios V7 Pulida — Edición y agenda

## Origen y alcance
- El ZIP recibido de V6 incluía 85 entradas de directorio y cero archivos. No es posible recuperar el contenido de código de esa versión. Se tomó el ZIP V5 Pulida anterior completo y se reconstruyeron las funciones descritas en V6: directorio, filtros, WhatsApp, cuenta existente, alta Solo taller y mantenimiento general. No se reemplazaron los estilos ni el catálogo del registro original. V.5 Final se consultó en `gerente/agenda-servicios.html`, `gerente/clientes-cuentas.html` (referencia de navegación, paneles y diseño); no se copió su persistencia ni se implementó avance automático de garantía.
- Se conservan C# .NET 10, Angular 21.2 (versiones del proyecto base), MySQL, Mediator/MediatR y el pipeline existente `IValidador<T>` (validación propia de V5, no FluentValidation). Separación de responsabilidades por capas, interfaces y repositorios. No se introdujo EF Core, otro framework ni una reestructura general.

## Cambios recuperados
- GetGuid en consultas del panel privado y registro de clientes; lectura por usuario autenticado.
- `14_actualizar_v6.sql` reconstruido: migración condicional para `numero_cliente`, catálogo existente con INSERT IGNORE y comprobaciones de roles/plan. No elimina datos ni reactiva catálogos desactivados.
- Solo taller: no crea fila en garantias, el cliente sigue teniendo motocicleta y plan en BD. El panel no presenta etapas obligatorias si no hay expediente; conserva historial aprobado.
- Directorio agrupado por cliente, búsqueda por FM/nombre/contacto/modelo/VIN, filtros por garantía, historial y acceso; pestaña de cuentas (habilitar cuenta sin ficha duplicada), mensajes de WhatsApp editables antes de abrir wa.me; envío manual.
- Servicio general independiente: selecciona técnico real activo con rol MECANICO, fecha, kilometraje y descripción. El gerente confirma y registra como APROBADO de tipo OTRO. No completa etapas de garantía. No se crea técnico ficticio. Se mantiene el flujo futuro de trabajos de garantía por separado.

## Edición
- Ruta `/clientes`, API `GET /api/clientes`.
- `PUT /api/clientes/{clienteId}`: modifica nombre completo (la tabla almacena un solo nombre), teléfono y correo de contacto. No modifica el email de login, contraseñas, roles, ID o número FM. Registro de auditoría anterior/nuevo, sin credenciales.
- `PUT /api/clientes/{clienteId}/motos/{motoId}`: comprueba propiedad actual y que esté activa; valida VIN, modelo/variante y fecha. No permite VIN duplicado. Modelo/color/fecha de compra se pueden corregir antes de que existan citas, trabajos, decisiones de garantía o propietarios anteriores. Después, solo VIN; las otras correcciones requieren un proceso de revisión posterior. Si la fecha cambia antes de actividad, se corrige fecha de inicio de la propiedad y las fechas del plan se recalculan a partir de la nueva compra. No se cambian origen, plan, garantía, propietario ni historial. La relación y UUID siguen intactos.
- `POST /api/clientes/{clienteId}/motos/{motoId}/servicios`: mantenimiento general confirmado.

## Agenda
- Ruta `/agenda`, `GET /api/agenda?desde=YYYY-MM-DD&hasta=YYYY-MM-DD`, `GET /api/agenda/unidades` (datos mínimos para seleccionar CFMOTO activa por VIN, nombre, FM, modelo), `POST /api/agenda` (alta) y `PUT /api/agenda/{id}` (transición/reprogramación).
- Permite citas CFMOTO registrada y citas de otras marcas con contacto, teléfono, marca y modelo; no crea portal para otras marcas. Fecha y hora de San Juan del Río (America/Mexico_City), duración de 15 a 480 minutos, motivo obligatorio. No se agenda en el pasado. Consulta por intervalo de hasta 93 días, agrupada por fecha, ordenada por hora, filtros de estado y búsqueda. Indicadores dentro del intervalo.
- Estados: PROGRAMADA inicial; CONFIRMADA por el gerente; CANCELADA conserva historial; reprogramación vuelve a PROGRAMADA. REALIZADA se consulta si ya existe en BD, pero no se marca desde agenda hasta integrar el trabajo validado. Las canceladas y realizadas no se reabren. No se marca automáticamente una etapa como realizada.
- Se evita traslape de citas abiertas de la misma motocicleta registrada con transacción y bloqueo de la motocicleta antes de consultar horarios. Se permiten citas simultáneas de distintas motos porque no se conoce capacidad ni puestos del taller. Para externas no existe identificador de unidad; no se promete detección de traslape de la misma moto externa. No se fijaron horarios comerciales ni aforo sin indicación.
- Para cambios, se compara estado y fecha de inicio esperados; la auditoría conserva estado, fecha y duración anterior/nueva. WhatsApp manual con mensaje adaptado al estado, no envíos automáticos.

## Organización y seguridad
- Domain: `Agenda/ReglasCita.cs`, `Registro/ReglasMotocicleta.cs`.
- Application: `Features/Clientes` y `Features/Agenda` con modelos, Commands/Queries, handlers, validadores; contratos en `Abstractions`. El cálculo de servicios es el mismo para cliente y gerente.
- Infrastructure: `MySqlDirectorioConsultasRepository`, `MySqlClientesGuardadoRepository`, `MySqlAgendaConsultasRepository`, `MySqlAgendaGuardadoRepository` y helper `MySqlComandos`. SQL parametrizado, cambios y auditoría en una transacción.
- API: `ClientesController`, `AgendaController`, configuración DI `Registro/ConfiguracionPostventa.cs`; las políticas exigen GERENTE y permisos por operación. Se usa el permiso existente `motocicletas.registrar` junto con `clientes.editar` para edición de motos; no se agrega un permiso de base nuevo en esta versión. CSRF y cookie HttpOnly existentes.
- Frontend: features `clientes` y `agenda`, cada uno con `modelos`, `modelos-vista`, `servicios`, `utilidades`, `vistas`. Componentes inyectan VM; los servicios HTTP manejan el acceso a API; estado y operaciones en VM. Estilo compartido `features/postventa/postventa.css`. Guardas de ruta y autorización en servidor.
- No es una auditoría de seguridad exhaustiva ni una prueba de concurrencia real. Los directorios se cargan completos para el tamaño académico actual, no se implementó paginación en servidor.

## Pruebas locales recomendadas (copia de la BD)
1. Arrancar API y Angular; confirmar compilación y que la sesión del gerente conserva el menú.
2. Abrir `/clientes`; buscar por FM, nombre, VIN y correo; comprobar que las motos están agrupadas. Abrir la pestaña de cuentas y habilitar una ficha sin cuenta (sin duplicarla). Comprobar acceso con cliente.
3. Editar nombre/teléfono/correo de contacto de un cliente de prueba; comprobar que el número FM y el email de login no cambian. Revisar auditoría.
4. Crear moto de prueba sin actividad, editar modelo/color/fecha, comprobar fechas a 3/6/12 meses; probar VIN ya existente (409). Después de crear una cita, comprobar que no se permiten cambios técnicos/fecha y que VIN sigue corregible.
5. Agenda: crear cita CFMOTO futura, crear otra de distinta moto en horario simultáneo, intentar una cita traslapada de la primera moto (409); confirmar, reprogramar (vuelve a PROGRAMADA), cancelar y consultar filtro CANCELADA. Verificar que la garantía no cambia.
6. Crear cita externa, confirmar que no genera cliente/portal. Probar motivo vacío, fecha pasada, duración fuera de rango y cambios sobre citas cerradas (400).
7. Verificar que usuario CLIENTE no puede acceder a `/clientes`, `/agenda` ni a sus APIs administrativas. Comprobar panel `/cliente` con dos cuentas distintas: cada una solo ve sus motos.
8. Registrar un mantenimiento general con técnico real y comprobar historial, kilometraje y descripción en ambos paneles; garantizar que las etapas no avanzan. Verificar `auditoria` para todas las operaciones.

## Verificación realizada y limitaciones
12/12 pruebas Node aprobadas; revisión estática de arquitectura y sintaxis TypeScript aprobadas. Se añadieron pruebas C# de reglas y validadores, no ejecutadas por ausencia de SDK .NET. No se logró instalar dependencias Angular (caché incompleta y tiempo de espera del registro); no se verificó compilación de templates, tipos Angular ni renderizado real. MySQL no está disponible, por lo que consultas, persistencia, migraciones y pruebas de integración quedan pendientes en Windows. No se ejecutó SQL sobre la BD del usuario. No se garantizan modificaciones locales ausentes del V6 recibido.

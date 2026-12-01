# Follow Motors V7.1 Pulida

## Base y alcance
Se modifica el ZIP V7 Pulida completo, con referencia al calendario de `gerente/agenda-servicios.html` y su JavaScript de V.5 Final. No se reconstruyen los módulos de registro, edición, panel de cliente, garantía ni trabajos. Se mantienen la autenticación, los permisos, la API y la estructura de capas.

## Agenda
- Escribir una parte del nombre, número FM, VIN, modelo o teléfono muestra hasta 8 coincidencias de las unidades autorizadas recuperadas del endpoint existente. La búsqueda ignora acentos y combina palabras en cualquier orden. Se selecciona por clic o flechas y Enter. Cambiar el texto invalida la selección anterior; no se puede guardar sin seleccionar una moto válida (excepto citas externas).
- El calendario consulta todo el mes con la API existente, por separado de los filtros del listado. Lunes a domingo, navegación por mes, cantidad de citas y puntos diarios. Seleccionar un día consulta sus citas y rellena la fecha del formulario si no ha pasado. Se puede volver al mes completo o consultar un intervalo personalizado.
- Tipo de servicio explícito, validado en Application y guardado en MySQL: PRIMER_SERVICIO (1), SEGUNDO_SERVICIO (2), TERCER_SERVICIO (3), MANTENIMIENTO, REPARACION, CONSULTA y GENERAL (1 cada uno). Los puntos de la API se obtienen de ReglasCita en Domain. La interfaz muestra una ayuda de peso al seleccionar tipo; duración en minutos y motivo continúan siendo campos independientes.
- 0 puntos: libre (gris); 1–3: tranquilo (verde); 4–5: moderado (amarillo); 6 o más: saturado (rojo). Se resolvió el límite de 3 a favor del rango verde. Las citas programadas, confirmadas y realizadas cuentan; las canceladas no. Los colores advierten, no prohíben agendar; permanece la validación de traslape para una misma moto. No se automatiza el estado de garantía.
- Crear, cancelar, confirmar y reprogramar refresca los datos del mes y del listado; los filtros de texto y estado no cambian la carga mensual. Los fallos de consulta se indican explícitamente, sin mostrar como libre un mes que no se pudo leer.

## Inicio del gerente
`ruta-sesion.ts` dirige al gerente que tiene los permisos del directorio a `/clientes`. El menú oculta Inicio/Dashboard para esa sesión, y `/inicio` conserva compatibilidad mediante un guard. El cliente puro sigue entrando a `/cliente`; otros perfiles o personal sin acceso al directorio conservan la pantalla de inicio de respaldo.

## Persistencia y arquitectura
- Domain: `Agenda/ReglasCita.cs` valida los códigos y determina puntos por tipo.
- Application: DTO de agenda y validadores de creación/reprogramación. No se modifican las operaciones de los Controllers ni se agrega SQL a los handlers.
- Infrastructure: repositorios `MySqlAgendaConsultasRepository` y `MySqlAgendaGuardadoRepository` leen/escriben `tipo_servicio`. El cambio se incluye en auditoría de altas y reprogramaciones y conserva las transacciones existentes.
- Frontend: `features/agenda/modelos`, `modelos-vista`, `utilidades`, `vistas`; se reutiliza `features/clientes/utilidades/directorio.ts` para búsqueda. El servicio HTTP existente no requiere nuevos endpoints.

## Actualización de la BD (obligatoria para una BD V7 existente)
1. Detener las aplicaciones anteriores y respaldar `follow_motors_v4_dev` desde Workbench (Server > Data Export, Dump Structure and Data).
2. Abrir `database/sql/16_actualizar_v7_1.sql` y ejecutar completo. Comprueba `SHOW COLUMNS FROM citas LIKE 'tipo_servicio'`. La migración es repetible y no borra registros.
3. Todas las citas anteriores sin clasificación se conservan con GENERAL, 1 punto; no se intenta inferir un servicio desde texto libre. Las citas abiertas pueden clasificarse al reprogramarlas, conservando la auditoría y volviendo a PROGRAMADA. Las citas cerradas no se editan.
4. Arrancar API y Angular desde esta versión (ver README). No ejecutar el instalador completo sobre una BD existente.

## Verificación
Ejecutado aquí: `npm test` (16/16), `python scripts/verificar_arquitectura.py`, comprobación de sintaxis TS e integridad del ZIP. Se agregaron pruebas C# de puntos y validación de tipo, pero no se pudieron ejecutar porque no hay SDK .NET. `npm ci --offline` no pudo instalar Angular por caché incompleta. No se ejecutó la compilación completa ni la integración con MySQL.

Pruebas locales recomendadas: `dotnet build`, `dotnet run --project backend/tests/FollowMotors.UnitTests/FollowMotors.UnitTests.csproj`, `npm ci`, `npm run build`. Entrar como gerente, confirmar que se abre `/clientes`, entrar a agenda, buscar por nombre/VIN, seleccionar una moto, agendar 1+2 puntos el mismo día (verde), añadir 2 (amarillo), añadir 1 (rojo), cancelar una cita y verificar que baja la carga, reprogramar a otro día/mes y verificar ambas fechas. Usar distintas motos o horarios no traslapados. Comprobar que el login de cliente, el historial y la edición previa siguen disponibles.

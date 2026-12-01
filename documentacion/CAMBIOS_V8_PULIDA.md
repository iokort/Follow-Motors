# V8 Pulida — flujo de taller y garantías

Base: FollowMotors_V7_1_Pulida.zip completo. Se mantienen login, catálogo, fotos, registro, edición, directorio, agenda, calendario por puntos y mensajes WhatsApp. No se reemplaza la base MySQL ni se inventan usuarios o trabajos.

## Preparación

1. Cierra las terminales de V7.1 y respalda la base `follow_motors_v4_dev` desde MySQL Workbench.
2. Ejecuta `database/sql/17_verificar_v8.sql` (solo lectura). La columna `citas.tipo_servicio` debe existir; si falta, ejecuta `16_actualizar_v7_1.sql`. Las tablas `trabajos` y `resoluciones_atraso` y sus relaciones forman parte de la BD original. No ejecutes INSTALAR_TODO sobre tu BD existente.
3. Comprueba los roles y permisos. MECANICO: agenda.ver, trabajos.registrar, trabajos.ver. GERENTE: los anteriores según su rol, trabajos.validar, trabajos.evaluar_atraso, trabajos.ver, usuarios.crear. Se encuentran en los catálogos iniciales. Si faltan, revisa la configuración antes de crear cuentas.
4. Extrae el ZIP en una carpeta nueva. Contiene backend, frontend, database y documentacion directamente en la raíz. El UserSecretsId de la API permanece intacto.
5. Sigue el README. No hay dependencias nuevas.

## Flujo de prueba manual con datos de desarrollo

- Entra con el gerente existente a Clientes y cuentas. Selecciona la etapa 1, 2 o 3: las motos se ordenan globalmente por fecha recomendada ascendente. La vista inicial conserva la agrupación por cliente. Por defecto se muestran etapas no realizadas; el filtro Realizados permite ver las aprobadas. Si no había filtro de garantía, se selecciona Vigente al elegir una etapa; puede cambiarse.
- En Validar trabajos, pulsa Crear mecánico. Introduce nombre, correo único y contraseña privada de al menos 12 caracteres. No se almacena la contraseña en claro. No hay cuenta predefinida.
- En Agenda de Taller, selecciona una moto con garantía vigente. El selector propone su siguiente etapa pendiente (1/2/3) si no tiene cita de garantía abierta. Las fechas siguen siendo 3/6/12 meses desde la compra, no desde la cita. Registra una cita para hoy a una hora futura (o usa una cita confirmada ya existente cuya fecha sea hoy o anterior). Confirma la cita como gerente.
- Consulta el cliente en una sesión distinta (ventana privada): su etapa muestra cita agendada/confirmada, fecha y plazo original. Actualiza manualmente o espera a la próxima actualización de 30 s mientras el panel esté abierto.
- En una tercera sesión, entra con la cuenta de mecánico. La agenda es compartida, no asignada por empleado. Citas programadas son de consulta; las confirmadas de hoy o antes permiten Completar servicio. Captura fecha real, km y descripción. El trabajo queda PENDIENTE, y la cita continúa CONFIRMADA. El panel de cliente/directorio muestra Pendiente de validación. No se avanza a la etapa siguiente todavía.
- Como gerente abre Validar trabajos: verás todos los trabajos pendientes de citas, sin restricción de intervalo. Revisa descripción, técnico, fecha y km. Si la fecha real supera la recomendada, aprobar exige justificar la aceptación de tolerancia; se registra en resoluciones_atraso. Si devuelves el trabajo, la observación es obligatoria. El mismo técnico puede corregirlo y reenviarlo; el historial de envíos y decisiones permanece en auditoria. Tras devolver también se puede cancelar la cita desde Agenda.
- Aprobar: una transacción marca trabajos.APROBADO y citas.REALIZADA, registra auditoría y (si aplica) la tolerancia. El siguiente servicio pendiente se recalcula; el historial del cliente incluye el trabajo aprobado. No se cambia automáticamente el estado legal/administrativo de garantía al completar el tercero ni por atraso.
- Verifica intentos negativos: no reservar otra cita para la misma etapa abierta; no agendar etapa 2 si 1 no está aprobada; no asignar etapas de garantía a motos externas/sin garantía vigente; no cancelar/reprogramar citas con trabajo pendiente; no aprobar dos veces; no aprobar el trabajo propio; un cliente no puede acceder a rutas de gerente o mecánico. Las citas antiguas duplicadas o fuera de orden deben resolverse manualmente antes de validar su etapa.
- Los servicios generales, reparaciones y consultas pueden registrarse por el mismo flujo sin avanzar una etapa. Se mantiene el registro manual del gerente para mantenimientos históricos generales sin cita, nunca como etapa de garantía.

## Arquitectura

- Domain/Agenda: ReglasCita y ReglasTrabajo (tipo de etapa, estados, transiciones y justificación).
- Application/Features/Taller: Commands, Handlers, Validators y Query de pendientes. Se conserva el IValidador existente (no se introduce FluentValidation). Las interfaces IGuardadoTaller e IGuardadoMecanico separan persistencia de taller y cuentas.
- Infrastructure: MySqlEtapasCita comprueba invariantes contra datos persistidos dentro de la transacción. MySqlTallerGuardadoRepository serializa cambios mediante bloqueos y guarda auditoría. MySqlMecanicoGuardadoRepository crea cuenta/rol de forma transaccional. Las consultas existentes de agenda, directorio y panel se amplían sin duplicar la fecha de vencimiento.
- Api/Controllers/TallerController: delega a Mediator; políticas separadas para mecánico, validación gerencial y creación de cuenta. Conserva autenticación por cookie y CSRF de la base.
- Angular: módulo features/taller con modelos, servicios HTTP, ViewModel y vistas. Rutas /mecanico y /validaciones. El directorio mantiene /clientes como inicio del gerente y los servicios son filtros, no menús. Los paneles se refrescan cada 30 s mientras están montados (sin interrumpir ediciones); la agenda conserva actualización manual. El calendario conserva puntos 1/2/3 y rangos 0 libre, 1–3 verde, 4–5 amarillo, 6+ rojo.

## Verificación realizada en el entorno de elaboración

- 20 pruebas Node de utilidades frontend: aprobadas.
- 44 archivos TS transpilan sin diagnósticos sintácticos; no equivale a compilación Angular ni verificación completa de tipos/templates.
- scripts/verificar_arquitectura.py: 6 controllers, 19 handlers; revisión estática aprobada (no es certificación SOLID).
- Se ampliaron pruebas .NET de dominio y proyección; no se ejecutaron porque no hay SDK .NET. No hay MySQL local ni dependencias Angular en caché; npm ci offline falla por paquetes no disponibles. Compilación e integración real pendientes.
- La agenda es compartida entre mecánicos, no incluye asignación individual, turnos, registro de inicio ni notificaciones push. Los paneles se actualizan por consulta, no por WebSocket. No se implementa autorización de garantía externa o cierre administrativo de garantía en este incremento.

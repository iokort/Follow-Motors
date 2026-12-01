USE follow_motors_v4_dev;

-- Semillas de ROLES y PERMISOS. Podran agregarse otros en el futuro.
-- No se crean cuentas ni contrasenas; el primer gerente se crea desde el backend.
INSERT INTO roles (codigo, nombre) VALUES
 ('DIRECTOR', 'Direccion y supervision'),
 ('GERENTE', 'Gerencia'),
 ('ASESOR', 'Asesor de servicio'),
 ('MECANICO', 'Tecnico de taller'),
 ('VENDEDOR', 'Ventas'),
 ('CAJA', 'Caja y cobros'),
 ('CLIENTE', 'Propietario con acceso');

INSERT INTO permisos (codigo, descripcion) VALUES
 ('usuarios.crear', 'Crear cuentas de acceso'),
 ('usuarios.editar', 'Modificar o desactivar usuarios'),
 ('roles.asignar', 'Asignar o retirar roles'),
 ('roles.gestionar', 'Configurar roles y sus permisos'),
 ('clientes.registrar', 'Registrar clientes'),
 ('clientes.editar', 'Editar informacion de clientes'),
 ('clientes.editar_propio', 'Editar datos personales propios'),
 ('motocicletas.registrar', 'Registrar motocicletas CFMOTO'),
 ('motocicletas.ver', 'Consultar motocicletas autorizadas'),
 ('motocicletas.transferir', 'Registrar cambio de propietario'),
 ('agenda.ver', 'Consultar citas autorizadas'),
 ('agenda.crear', 'Agendar citas de taller'),
 ('agenda.modificar', 'Reprogramar o cancelar citas'),
 ('trabajos.registrar', 'Registrar trabajos realizados'),
 ('trabajos.ver', 'Consultar trabajos autorizados'),
 ('trabajos.validar', 'Aprobar o rechazar trabajos'),
 ('trabajos.evaluar_atraso', 'Resolver tolerancia de atraso'),
 ('garantias.ver', 'Consultar garantias autorizadas'),
 ('garantias.decidir', 'Resolver estados de garantia'),
 ('garantias.autorizar_externa', 'Reconocer garantia de CFMOTO de otra agencia'),
 ('auditoria.ver', 'Consultar auditoria'),
 ('notificaciones.ver', 'Consultar notificaciones pertinentes'),
 ('modelos.gestionar', 'Administrar catalogo de modelos y variantes'),
 ('reportes.ver', 'Consultar reportes autorizados');

-- Matriz inicial conservadora: revisarla con el responsable antes de publicar.
-- El gerente actual acumula operaciones de asesor y supervisa trabajos.
INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'DIRECTOR', codigo FROM permisos
WHERE codigo IN ('usuarios.editar', 'roles.asignar', 'roles.gestionar',
 'garantias.ver', 'garantias.decidir', 'garantias.autorizar_externa',
 'motocicletas.ver', 'trabajos.ver', 'auditoria.ver', 'reportes.ver', 'notificaciones.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'GERENTE', codigo FROM permisos
WHERE codigo IN ('usuarios.crear', 'usuarios.editar', 'clientes.registrar', 'clientes.editar',
 'motocicletas.registrar', 'motocicletas.ver', 'motocicletas.transferir',
 'agenda.ver', 'agenda.crear', 'agenda.modificar', 'trabajos.registrar', 'trabajos.ver',
 'trabajos.validar', 'trabajos.evaluar_atraso', 'garantias.ver', 'garantias.decidir',
 'garantias.autorizar_externa', 'notificaciones.ver', 'modelos.gestionar', 'reportes.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'ASESOR', codigo FROM permisos
WHERE codigo IN ('clientes.registrar', 'clientes.editar', 'motocicletas.registrar',
 'motocicletas.ver', 'agenda.ver', 'agenda.crear', 'agenda.modificar',
 'trabajos.ver', 'trabajos.evaluar_atraso', 'garantias.ver', 'notificaciones.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'MECANICO', codigo FROM permisos
WHERE codigo IN ('agenda.ver', 'motocicletas.ver', 'trabajos.registrar',
 'trabajos.ver', 'notificaciones.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'VENDEDOR', codigo FROM permisos
WHERE codigo IN ('clientes.registrar', 'motocicletas.registrar', 'motocicletas.ver',
 'notificaciones.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'CAJA', codigo FROM permisos
WHERE codigo IN ('clientes.registrar', 'notificaciones.ver');

INSERT INTO roles_permisos (rol_codigo, permiso_codigo)
SELECT 'CLIENTE', codigo FROM permisos
WHERE codigo IN ('clientes.editar_propio', 'motocicletas.ver', 'trabajos.ver',
 'garantias.ver', 'notificaciones.ver');

-- Regla historica: 3/6/12 meses a partir de la fecha de COMPRA.
INSERT INTO planes_mantenimiento (codigo, nombre, meses_posteriores)
VALUES ('CFMOTO_2026_V1', 'Tres servicios obligatorios - 2026', 6);

INSERT INTO etapas_mantenimiento (plan_id, numero_etapa, meses_desde_compra, dias_aviso, nombre)
SELECT id, 1, 3, 30, 'Primer servicio'
FROM planes_mantenimiento WHERE codigo = 'CFMOTO_2026_V1';
INSERT INTO etapas_mantenimiento (plan_id, numero_etapa, meses_desde_compra, dias_aviso, nombre)
SELECT id, 2, 6, 30, 'Segundo servicio'
FROM planes_mantenimiento WHERE codigo = 'CFMOTO_2026_V1';
INSERT INTO etapas_mantenimiento (plan_id, numero_etapa, meses_desde_compra, dias_aviso, nombre)
SELECT id, 3, 12, 30, 'Tercer servicio'
FROM planes_mantenimiento WHERE codigo = 'CFMOTO_2026_V1';

-- No insertamos modelos/versiones oficiales sin confirmar el catalogo de Follow Motors.
-- Ejemplos de altas de catalogo en 08_ejemplo_catalogo_opcional.sql.

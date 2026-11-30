-- SOLO BASE NUEVA Y VACIA; NO EJECUTAR EN BASES CON DATOS.
-- Incluye numero_cliente desde el inicio, por eso NO hay que ejecutar 10_numero_cliente_migracion.sql.
-- Compatibilidad: MySQL 8.x. Cambiar el nombre de BD requiere revisar todos los scripts.

-- ======= 00_crear_base.sql =======
CREATE DATABASE follow_motors_v4_dev
  CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE follow_motors_v4_dev;
SELECT DATABASE() AS base_seleccionada, VERSION() AS version_mysql;

-- ======= 01_identidad_y_clientes.sql =======
USE follow_motors_v4_dev;

-- Las cuentas sirven para acceder al portal. Una persona puede tener varios roles.
-- El correo se normaliza (TRIM + minusculas) en Application al crear/autenticar.
CREATE TABLE usuarios (
    id CHAR(36) NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    correo VARCHAR(254) NOT NULL,
    hash_password VARCHAR(255) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    creado_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_correo (correo),
    CONSTRAINT ck_usuarios_nombre CHECK (CHAR_LENGTH(TRIM(nombre)) > 0),
    CONSTRAINT ck_usuarios_hash CHECK (CHAR_LENGTH(TRIM(hash_password)) > 0)
) ENGINE=InnoDB;

-- Roles como filas, no columnas fijas de usuario ni ENUM.
CREATE TABLE roles (
    codigo VARCHAR(50) NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    PRIMARY KEY (codigo)
) ENGINE=InnoDB;

CREATE TABLE permisos (
    codigo VARCHAR(90) NOT NULL,
    descripcion VARCHAR(200) NOT NULL,
    PRIMARY KEY (codigo)
) ENGINE=InnoDB;

CREATE TABLE usuarios_roles (
    usuario_id CHAR(36) NOT NULL,
    rol_codigo VARCHAR(50) NOT NULL,
    PRIMARY KEY (usuario_id, rol_codigo),
    CONSTRAINT fk_ur_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id),
    CONSTRAINT fk_ur_rol FOREIGN KEY (rol_codigo) REFERENCES roles(codigo)
) ENGINE=InnoDB;

CREATE TABLE roles_permisos (
    rol_codigo VARCHAR(50) NOT NULL,
    permiso_codigo VARCHAR(90) NOT NULL,
    PRIMARY KEY (rol_codigo, permiso_codigo),
    CONSTRAINT fk_rp_rol FOREIGN KEY (rol_codigo) REFERENCES roles(codigo),
    CONSTRAINT fk_rp_permiso FOREIGN KEY (permiso_codigo) REFERENCES permisos(codigo)
) ENGINE=InnoDB;

-- Un cliente puede existir sin login. NO forzar UNIQUE en contacto: familias comparten correo/telefono.
-- usuario_id UNIQUE (admite varios NULL) impide ligar una cuenta a dos fichas de cliente.
CREATE TABLE clientes (
    id CHAR(36) NOT NULL,
    -- Numero visible FM-0001, independiente del UUID usado por las relaciones.
    numero_cliente BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    usuario_id CHAR(36) NULL,
    nombre VARCHAR(150) NOT NULL,
    telefono VARCHAR(25) NULL,
    correo_contacto VARCHAR(254) NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    registrado_por CHAR(36) NULL,
    creado_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_clientes_numero_cliente (numero_cliente),
    UNIQUE KEY uq_clientes_usuario (usuario_id),
    KEY idx_clientes_nombre (nombre),
    CONSTRAINT ck_clientes_nombre CHECK (CHAR_LENGTH(TRIM(nombre)) > 0),
    CONSTRAINT fk_clientes_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id),
    CONSTRAINT fk_clientes_registrador FOREIGN KEY (registrado_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ======= 02_motocicletas_y_mantenimiento.sql =======
USE follow_motors_v4_dev;

-- El catalogo representa SOLO modelos CFMOTO admitidos en el portal.
-- Agregar otras marcas al taller NO implica insertarlas en este catalogo.
CREATE TABLE modelos_cfmoto (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(50) NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    PRIMARY KEY (id),
    UNIQUE KEY uq_modelos_codigo (codigo)
) ENGINE=InnoDB;

CREATE TABLE variantes_cfmoto (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    modelo_id BIGINT UNSIGNED NOT NULL,
    codigo VARCHAR(50) NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    PRIMARY KEY (id),
    UNIQUE KEY uq_variantes_modelo_codigo (modelo_id, codigo),
    -- Permite FK compuesta para evitar asignar una variante de otro modelo a una moto.
    UNIQUE KEY uq_variantes_modelo_id (modelo_id, id),
    CONSTRAINT fk_variantes_modelo FOREIGN KEY (modelo_id) REFERENCES modelos_cfmoto(id)
) ENGINE=InnoDB;

-- Cada plan se versiona. Cuando se asigne a motos, nunca editar sus etapas historicas:
-- crear un plan nuevo si cambia la politica.
CREATE TABLE planes_mantenimiento (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    codigo VARCHAR(40) NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    meses_posteriores SMALLINT UNSIGNED NOT NULL DEFAULT 6,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    creado_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_planes_codigo (codigo),
    CONSTRAINT ck_plan_posteriores CHECK (meses_posteriores > 0)
) ENGINE=InnoDB;

-- Etapas de garantia a 3, 6, 12 meses DESDE FECHA DE COMPRA, no desde el servicio anterior.
CREATE TABLE etapas_mantenimiento (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    plan_id BIGINT UNSIGNED NOT NULL,
    numero_etapa SMALLINT UNSIGNED NOT NULL,
    meses_desde_compra SMALLINT UNSIGNED NOT NULL,
    dias_aviso SMALLINT UNSIGNED NOT NULL DEFAULT 30,
    nombre VARCHAR(100) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_etapas_numero (plan_id, numero_etapa),
    UNIQUE KEY uq_etapas_mes (plan_id, meses_desde_compra),
    CONSTRAINT ck_etapas_numero CHECK (numero_etapa > 0),
    CONSTRAINT ck_etapas_mes CHECK (meses_desde_compra > 0),
    CONSTRAINT fk_etapas_plan FOREIGN KEY (plan_id) REFERENCES planes_mantenimiento(id)
) ENGINE=InnoDB;

-- La moto es CFMOTO por pertenecer al catalogo CFMOTO; no duplicamos columna 'marca'.
-- El propietario actual NO se duplica aqui: se consulta en historial_propietarios.
CREATE TABLE motocicletas (
    id CHAR(36) NOT NULL,
    modelo_id BIGINT UNSIGNED NOT NULL,
    variante_id BIGINT UNSIGNED NULL,
    plan_id BIGINT UNSIGNED NOT NULL,
    vin VARCHAR(32) NOT NULL,
    fecha_compra DATE NOT NULL,
    origen ENUM('FOLLOW_MOTORS', 'OTRA_AGENCIA') NOT NULL,
    agencia_origen VARCHAR(150) NULL,
    estado ENUM('ACTIVA', 'INACTIVA') NOT NULL DEFAULT 'ACTIVA',
    registrada_por CHAR(36) NOT NULL,
    creada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_motocicletas_vin (vin),
    KEY idx_motocicletas_modelo_variante (modelo_id, variante_id),
    KEY idx_motocicletas_plan (plan_id),
    CONSTRAINT ck_motocicletas_vin CHECK (CHAR_LENGTH(TRIM(vin)) > 0),
    CONSTRAINT ck_motocicletas_origen CHECK (
        origen <> 'FOLLOW_MOTORS' OR agencia_origen IS NULL
    ),
    CONSTRAINT fk_motocicletas_modelo FOREIGN KEY (modelo_id) REFERENCES modelos_cfmoto(id),
    CONSTRAINT fk_motocicletas_variante FOREIGN KEY (modelo_id, variante_id)
        REFERENCES variantes_cfmoto(modelo_id, id),
    CONSTRAINT fk_motocicletas_plan FOREIGN KEY (plan_id) REFERENCES planes_mantenimiento(id),
    CONSTRAINT fk_motocicletas_registrador FOREIGN KEY (registrada_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- Una sola fila con fecha_fin=NULL por motocicleta; tantas filas historicas como haga falta.
-- La entidad/handler crea moto + primera propiedad de manera atomica.
CREATE TABLE historial_propietarios (
    id CHAR(36) NOT NULL,
    motocicleta_id CHAR(36) NOT NULL,
    cliente_id CHAR(36) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NULL,
    motivo VARCHAR(300) NULL,
    registrado_por CHAR(36) NOT NULL,
    propietario_actual_guard TINYINT GENERATED ALWAYS AS (
        CASE WHEN fecha_fin IS NULL THEN 1 ELSE NULL END
    ) STORED,
    PRIMARY KEY (id),
    UNIQUE KEY uq_historial_propietario_actual (motocicleta_id, propietario_actual_guard),
    KEY idx_historial_cliente (cliente_id),
    CONSTRAINT ck_historial_fechas CHECK (fecha_fin IS NULL OR fecha_fin >= fecha_inicio),
    CONSTRAINT fk_historial_moto FOREIGN KEY (motocicleta_id) REFERENCES motocicletas(id),
    CONSTRAINT fk_historial_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id),
    CONSTRAINT fk_historial_actor FOREIGN KEY (registrado_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ======= 03_garantias_citas_y_trabajos.sql =======
USE follow_motors_v4_dev;

-- El estado inicial NO tiene DEFAULT: el Handler debe decidir segun origen.
-- FOLLOW_MOTORS => VIGENTE; OTRA_AGENCIA => PENDIENTE_REVISION.
-- La garantia no guarda fecha_inicio duplicada: usar motocicletas.fecha_compra.
CREATE TABLE garantias (
    id CHAR(36) NOT NULL,
    motocicleta_id CHAR(36) NOT NULL,
    estado ENUM('PENDIENTE_REVISION', 'VIGENTE', 'INVALIDADA', 'FINALIZADA', 'NO_RECONOCIDA') NOT NULL,
    creada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    actualizada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_garantias_moto (motocicleta_id),
    CONSTRAINT fk_garantias_moto FOREIGN KEY (motocicleta_id) REFERENCES motocicletas(id)
) ENGINE=InnoDB;

-- Una cita CFMOTO usa unidad registrada; EXTERNA guarda datos basicos sin crear moto del portal.
CREATE TABLE citas (
    id CHAR(36) NOT NULL,
    tipo_motocicleta ENUM('CFMOTO', 'EXTERNA') NOT NULL,
    motocicleta_id CHAR(36) NULL,
    marca_externa VARCHAR(100) NULL,
    modelo_externo VARCHAR(150) NULL,
    contacto_externo VARCHAR(150) NULL,
    telefono_externo VARCHAR(25) NULL,
    inicio_local DATETIME NOT NULL,
    zona_horaria VARCHAR(64) NOT NULL DEFAULT 'America/Mexico_City',
    duracion_minutos SMALLINT UNSIGNED NOT NULL DEFAULT 60,
    tipo_servicio ENUM('GENERAL','PRIMER_SERVICIO','SEGUNDO_SERVICIO','TERCER_SERVICIO','MANTENIMIENTO','REPARACION','CONSULTA') NOT NULL DEFAULT 'GENERAL',
    motivo VARCHAR(400) NOT NULL,
    estado ENUM('PROGRAMADA', 'CONFIRMADA', 'CANCELADA', 'REALIZADA') NOT NULL DEFAULT 'PROGRAMADA',
    registrada_por CHAR(36) NOT NULL,
    creada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    KEY idx_citas_fecha (inicio_local, estado),
    KEY idx_citas_moto (motocicleta_id),
    CONSTRAINT ck_citas_duracion CHECK (duracion_minutos > 0),
    CONSTRAINT ck_citas_motivo CHECK (CHAR_LENGTH(TRIM(motivo)) > 0),
    CONSTRAINT ck_citas_tipo CHECK (
        (tipo_motocicleta = 'CFMOTO'
         AND motocicleta_id IS NOT NULL
         AND marca_externa IS NULL AND modelo_externo IS NULL
         AND contacto_externo IS NULL AND telefono_externo IS NULL)
        OR
        (tipo_motocicleta = 'EXTERNA'
         AND motocicleta_id IS NULL
         AND marca_externa IS NOT NULL AND CHAR_LENGTH(TRIM(marca_externa)) > 0
         AND modelo_externo IS NOT NULL AND CHAR_LENGTH(TRIM(modelo_externo)) > 0
         AND contacto_externo IS NOT NULL AND CHAR_LENGTH(TRIM(contacto_externo)) > 0)
    ),
    CONSTRAINT fk_citas_moto FOREIGN KEY (motocicleta_id) REFERENCES motocicletas(id),
    CONSTRAINT fk_citas_registrador FOREIGN KEY (registrada_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- Los trabajos externos se relacionan con una cita EXTERNA y no con motocicletas del portal.
-- Para un trabajo sin cita, se requiere una motocicleta CFMOTO registrada.
-- Un trabajo de garantia SIEMPRE tiene moto CFMOTO + etapa del plan.
CREATE TABLE trabajos (
    id CHAR(36) NOT NULL,
    motocicleta_id CHAR(36) NULL,
    cita_id CHAR(36) NULL,
    tipo ENUM('GARANTIA', 'POST_GARANTIA', 'OTRO') NOT NULL,
    etapa_id BIGINT UNSIGNED NULL,
    mecanico_id CHAR(36) NOT NULL,
    fecha_realizacion DATE NOT NULL,
    kilometraje_informativo INT UNSIGNED NOT NULL,
    descripcion TEXT NOT NULL,
    evidencia_foto MEDIUMTEXT NULL,
    entregada_utc DATETIME(6) NULL,
    entregada_por CHAR(36) NULL,
    estado ENUM('PENDIENTE', 'APROBADO', 'RECHAZADO') NOT NULL DEFAULT 'PENDIENTE',
    validador_id CHAR(36) NULL,
    fecha_validacion_utc DATETIME(6) NULL,
    dentro_plazo BOOLEAN NULL,
    observaciones VARCHAR(1500) NULL,
    etapa_aprobada_guard BIGINT UNSIGNED GENERATED ALWAYS AS (
        CASE WHEN estado = 'APROBADO' AND tipo = 'GARANTIA'
             THEN etapa_id ELSE NULL END
    ) STORED,
    PRIMARY KEY (id),
    UNIQUE KEY uq_trabajos_cita (cita_id),
    UNIQUE KEY uq_trabajos_etapa_aprobada (motocicleta_id, etapa_aprobada_guard),
    KEY idx_trabajos_moto_fecha (motocicleta_id, fecha_realizacion),
    KEY idx_trabajos_pendientes (estado, fecha_realizacion),
    CONSTRAINT ck_trabajos_referencia CHECK (
        motocicleta_id IS NOT NULL OR cita_id IS NOT NULL
    ),
    CONSTRAINT ck_trabajos_tipo CHECK (
        (tipo = 'GARANTIA' AND motocicleta_id IS NOT NULL AND etapa_id IS NOT NULL)
        OR (tipo <> 'GARANTIA' AND etapa_id IS NULL)
    ),
    CONSTRAINT ck_trabajos_descripcion CHECK (CHAR_LENGTH(TRIM(descripcion)) > 0),
    CONSTRAINT ck_trabajos_validacion CHECK (
        (estado = 'PENDIENTE' AND validador_id IS NULL AND fecha_validacion_utc IS NULL)
        OR
        (estado IN ('APROBADO', 'RECHAZADO')
         AND validador_id IS NOT NULL AND fecha_validacion_utc IS NOT NULL)
    ),
    CONSTRAINT ck_trabajos_plazo_aprobado CHECK (
        NOT (estado = 'APROBADO' AND tipo = 'GARANTIA') OR dentro_plazo IS NOT NULL
    ),
    CONSTRAINT fk_trabajos_moto FOREIGN KEY (motocicleta_id) REFERENCES motocicletas(id),
    CONSTRAINT fk_trabajos_cita FOREIGN KEY (cita_id) REFERENCES citas(id),
    CONSTRAINT fk_trabajos_etapa FOREIGN KEY (etapa_id) REFERENCES etapas_mantenimiento(id),
    CONSTRAINT fk_trabajos_entrega_actor FOREIGN KEY (entregada_por) REFERENCES usuarios(id),
    CONSTRAINT fk_trabajos_mecanico FOREIGN KEY (mecanico_id) REFERENCES usuarios(id),
    CONSTRAINT fk_trabajos_validador FOREIGN KEY (validador_id) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- El asesor determina tolerancia para un trabajo de garantia atrasado.
-- La aprobacion definitiva del trabajo sigue siendo responsabilidad del gerente.
-- No se repite en trabajos: esta decision tiene autor, motivo y fecha propios.
CREATE TABLE resoluciones_atraso (
    id CHAR(36) NOT NULL,
    trabajo_id CHAR(36) NOT NULL,
    dias_atraso SMALLINT UNSIGNED NOT NULL,
    decision ENUM('ACEPTAR', 'RECHAZAR') NOT NULL,
    motivo VARCHAR(1000) NOT NULL,
    resuelta_por CHAR(36) NOT NULL,
    resuelta_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_resoluciones_trabajo (trabajo_id),
    CONSTRAINT ck_resoluciones_atraso CHECK (dias_atraso > 0),
    CONSTRAINT ck_resoluciones_motivo CHECK (CHAR_LENGTH(TRIM(motivo)) > 0),
    CONSTRAINT fk_resoluciones_trabajo FOREIGN KEY (trabajo_id) REFERENCES trabajos(id),
    CONSTRAINT fk_resoluciones_asesor FOREIGN KEY (resuelta_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- Historial de transiciones de garantia (autorizacion externa, invalidacion, etc.).
-- Si trabajo_id no es NULL, el Handler verifica que corresponda a la motocicleta de la garantia.
CREATE TABLE decisiones_garantia (
    id CHAR(36) NOT NULL,
    garantia_id CHAR(36) NOT NULL,
    trabajo_id CHAR(36) NULL,
    decision ENUM('RECONOCER', 'MANTENER', 'INVALIDAR', 'NO_RECONOCER', 'FINALIZAR') NOT NULL,
    motivo VARCHAR(1000) NOT NULL,
    decidida_por CHAR(36) NOT NULL,
    decidida_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    KEY idx_decisiones_garantia (garantia_id, decidida_utc),
    CONSTRAINT ck_decisiones_motivo CHECK (CHAR_LENGTH(TRIM(motivo)) > 0),
    CONSTRAINT fk_decisiones_garantia FOREIGN KEY (garantia_id) REFERENCES garantias(id),
    CONSTRAINT fk_decisiones_trabajo FOREIGN KEY (trabajo_id) REFERENCES trabajos(id),
    CONSTRAINT fk_decisiones_actor FOREIGN KEY (decidida_por) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ======= 04_auditoria_y_notificaciones.sql =======
USE follow_motors_v4_dev;

-- Bitacora de cambios sensibles. entidad_id VARCHAR permite IDs UUID o numericos.
-- Nunca introducir contrasenas, hashes, tokens o claves dentro de detalle JSON.
CREATE TABLE auditoria (
    id CHAR(36) NOT NULL,
    actor_tipo ENUM('USUARIO', 'SISTEMA') NOT NULL,
    actor_id CHAR(36) NULL,
    accion VARCHAR(100) NOT NULL,
    entidad VARCHAR(90) NOT NULL,
    entidad_id VARCHAR(64) NOT NULL,
    detalle JSON NOT NULL,
    fecha_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    KEY idx_auditoria_entidad (entidad, entidad_id, fecha_utc),
    KEY idx_auditoria_actor (actor_id, fecha_utc),
    CONSTRAINT ck_auditoria_actor CHECK (
        (actor_tipo = 'SISTEMA' AND actor_id IS NULL)
        OR (actor_tipo = 'USUARIO' AND actor_id IS NOT NULL)
    ),
    CONSTRAINT fk_auditoria_actor FOREIGN KEY (actor_id) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- Outbox para enviar avisos asincronos por WhatsApp/correo.
-- Una misma clave logica puede enviarse por dos medios sin colisionar.
CREATE TABLE notificaciones_salida (
    id CHAR(36) NOT NULL,
    cliente_id CHAR(36) NOT NULL,
    evento VARCHAR(100) NOT NULL,
    medio ENUM('WHATSAPP', 'CORREO') NOT NULL,
    contenido JSON NOT NULL,
    clave_idempotencia VARCHAR(150) NOT NULL,
    estado ENUM('PENDIENTE', 'EN_PROCESO', 'ENVIADA', 'ERROR') NOT NULL DEFAULT 'PENDIENTE',
    intentos SMALLINT UNSIGNED NOT NULL DEFAULT 0,
    ultimo_error VARCHAR(800) NULL,
    creada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    procesada_utc DATETIME(6) NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_salida_medio_evento (medio, clave_idempotencia),
    KEY idx_salida_pendientes (estado, creada_utc),
    CONSTRAINT fk_salida_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id)
) ENGINE=InnoDB;

-- Avisos dentro de la aplicacion para cualquier usuario: cliente, gerente, tecnico, etc.
CREATE TABLE notificaciones_internas (
    id CHAR(36) NOT NULL,
    destinatario_usuario_id CHAR(36) NOT NULL,
    asunto VARCHAR(160) NOT NULL,
    mensaje TEXT NOT NULL,
    evento VARCHAR(100) NOT NULL,
    entidad VARCHAR(90) NULL,
    entidad_id VARCHAR(64) NULL,
    creada_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    leida_utc DATETIME(6) NULL,
    PRIMARY KEY (id),
    KEY idx_internas_bandeja (destinatario_usuario_id, leida_utc, creada_utc),
    CONSTRAINT ck_internas_asunto CHECK (CHAR_LENGTH(TRIM(asunto)) > 0),
    CONSTRAINT fk_internas_destinatario FOREIGN KEY (destinatario_usuario_id) REFERENCES usuarios(id)
) ENGINE=InnoDB;

-- ======= 05_catalogos_iniciales.sql =======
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

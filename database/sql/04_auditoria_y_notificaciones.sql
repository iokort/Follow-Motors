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

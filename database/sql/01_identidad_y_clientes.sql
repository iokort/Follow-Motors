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

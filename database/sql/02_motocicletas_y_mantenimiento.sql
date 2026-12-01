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

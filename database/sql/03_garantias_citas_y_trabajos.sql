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

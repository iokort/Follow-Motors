USE follow_motors_v4_dev;
-- Ejecutar después de respaldar la BD. No elimina citas ni modifica garantías.
-- Las citas anteriores quedan GENERAL (1 punto) hasta clasificarlas al reprogramar.
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns
    WHERE table_schema=DATABASE() AND table_name='citas' AND column_name='tipo_servicio'),
    'SELECT ''tipo_servicio ya existe'' AS resultado',
    'ALTER TABLE citas ADD COLUMN tipo_servicio ENUM(''GENERAL'',''PRIMER_SERVICIO'',''SEGUNDO_SERVICIO'',''TERCER_SERVICIO'',''MANTENIMIENTO'',''REPARACION'',''CONSULTA'') NOT NULL DEFAULT ''GENERAL'' AFTER duracion_minutos');
PREPARE actualizar_agenda FROM @ddl;
EXECUTE actualizar_agenda;
DEALLOCATE PREPARE actualizar_agenda;
SHOW COLUMNS FROM citas LIKE 'tipo_servicio';
SELECT tipo_servicio,COUNT(*) AS citas FROM citas GROUP BY tipo_servicio;

USE follow_motors_v4_dev;
-- V9: respaldo recomendado. No elimina registros existentes.
SET @sql = IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='trabajos' AND COLUMN_NAME='evidencia_foto'), 'SELECT 1', 'ALTER TABLE trabajos ADD COLUMN evidencia_foto MEDIUMTEXT NULL');
PREPARE s FROM @sql; EXECUTE s; DEALLOCATE PREPARE s;
SET @sql = IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='trabajos' AND COLUMN_NAME='entregada_utc'), 'SELECT 1', 'ALTER TABLE trabajos ADD COLUMN entregada_utc DATETIME(6) NULL');
PREPARE s FROM @sql; EXECUTE s; DEALLOCATE PREPARE s;
SET @sql = IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='trabajos' AND COLUMN_NAME='entregada_por'), 'SELECT 1', 'ALTER TABLE trabajos ADD COLUMN entregada_por CHAR(36) NULL, ADD CONSTRAINT fk_trabajos_entrega_actor FOREIGN KEY (entregada_por) REFERENCES usuarios(id)');
PREPARE s FROM @sql; EXECUTE s; DEALLOCATE PREPARE s;
SHOW COLUMNS FROM trabajos WHERE Field IN ('evidencia_foto','entregada_utc','entregada_por');

SELECT r.codigo,r.activo,rp.permiso_codigo FROM roles r LEFT JOIN roles_permisos rp ON rp.rol_codigo=r.codigo AND rp.permiso_codigo='reportes.ver' WHERE r.codigo IN ('GERENTE','DIRECTOR');

USE follow_motors_v4_dev;
-- Respaldo previo. Solo agrega numero_cliente si falta.
-- Conserva los identificadores UUID y todas las relaciones existentes.
SET @sentencia = IF(EXISTS(SELECT 1 FROM information_schema.columns
 WHERE table_schema=DATABASE() AND table_name='clientes' AND column_name='numero_cliente'),
 'SELECT ''numero_cliente ya existe'' AS estado',
 'ALTER TABLE clientes ADD COLUMN numero_cliente BIGINT UNSIGNED NOT NULL AUTO_INCREMENT, ADD UNIQUE KEY uq_clientes_numero_cliente (numero_cliente)');
PREPARE migracion FROM @sentencia;
EXECUTE migracion;
DEALLOCATE PREPARE migracion;

SHOW COLUMNS FROM clientes LIKE 'numero_cliente';
SELECT id, numero_cliente, nombre, correo_contacto FROM clientes ORDER BY numero_cliente LIMIT 20;

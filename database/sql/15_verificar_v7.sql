USE follow_motors_v4_dev;
-- Solo lectura; no modifica datos ni tablas. V7 usa el esquema V4/V5.
SHOW COLUMNS FROM clientes LIKE 'numero_cliente';
SHOW COLUMNS FROM citas;
SHOW COLUMNS FROM motocicletas;
SELECT codigo,activo FROM roles WHERE codigo IN ('GERENTE','CLIENTE','MECANICO');
SELECT permiso_codigo FROM roles_permisos WHERE rol_codigo='GERENTE' ORDER BY permiso_codigo;
SELECT COUNT(*) AS clientes FROM clientes;
SELECT COUNT(*) AS motocicletas FROM motocicletas;
SELECT COUNT(*) AS citas FROM citas;
SELECT COUNT(*) AS modelos_activos FROM modelos_cfmoto WHERE activo=TRUE;

-- Consultas de SOLO LECTURA. NO contiene credenciales ni modifica registros.
USE follow_motors_v4_dev;

SELECT DATABASE() AS esquema_actual;
SELECT COUNT(*) AS total_tablas
FROM information_schema.tables
WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE';

SELECT codigo, nombre, activo FROM roles ORDER BY codigo;
SELECT COUNT(*) AS total_permisos FROM permisos;
SELECT rol_codigo, COUNT(*) AS permisos_por_rol
FROM roles_permisos GROUP BY rol_codigo ORDER BY rol_codigo;

-- Ejecutar tras crear el primer gerente. No mostramos los hashes.
SELECT u.id, u.nombre, u.correo, u.activo, ur.rol_codigo
FROM usuarios u
INNER JOIN usuarios_roles ur ON ur.usuario_id = u.id
WHERE ur.rol_codigo = 'GERENTE';

-- Todos los permisos efectivos del gerente inicial, sin contrasena.
SELECT u.correo, p.codigo AS permiso
FROM usuarios u
INNER JOIN usuarios_roles ur ON ur.usuario_id = u.id
INNER JOIN roles r ON r.codigo = ur.rol_codigo AND r.activo = TRUE
INNER JOIN roles_permisos rp ON rp.rol_codigo = r.codigo
INNER JOIN permisos p ON p.codigo = rp.permiso_codigo
WHERE ur.rol_codigo = 'GERENTE'
ORDER BY u.correo, p.codigo;

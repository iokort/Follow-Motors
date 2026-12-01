USE follow_motors_v4_dev;
-- Solo diagnostico. No modifica datos ni tablas. V8 reutiliza citas y trabajos existentes.
SHOW COLUMNS FROM citas LIKE 'tipo_servicio';
SHOW COLUMNS FROM trabajos;
SHOW COLUMNS FROM resoluciones_atraso;
SELECT r.codigo,r.activo,rp.permiso_codigo FROM roles r JOIN roles_permisos rp ON rp.rol_codigo=r.codigo WHERE r.codigo IN ('MECANICO','GERENTE') ORDER BY r.codigo,rp.permiso_codigo;
SELECT c.estado,COUNT(*) AS citas FROM citas c GROUP BY c.estado;
SELECT estado,COUNT(*) AS trabajos FROM trabajos GROUP BY estado;
-- Detectar citas antiguas duplicadas por etapa: resolver manualmente en Agenda, no eliminar filas.
SELECT motocicleta_id,tipo_servicio,COUNT(*) AS abiertas FROM citas WHERE estado IN ('PROGRAMADA','CONFIRMADA') AND tipo_servicio IN ('PRIMER_SERVICIO','SEGUNDO_SERVICIO','TERCER_SERVICIO') GROUP BY motocicleta_id,tipo_servicio HAVING COUNT(*)>1;

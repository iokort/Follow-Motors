USE follow_motors_v4_dev;

-- SOLO LECTURA. Ayuda a diagnosticar por que no aparecen modelos guardables.
-- No crea ni modifica tablas, usuarios, motos o garantias.
SELECT 'Modelos activos' AS indicador, COUNT(*) AS total
  FROM modelos_cfmoto WHERE activo = TRUE
UNION ALL
SELECT 'Variantes activas', COUNT(*) FROM variantes_cfmoto WHERE activo = TRUE
UNION ALL
SELECT 'Planes activos', COUNT(*) FROM planes_mantenimiento WHERE activo = TRUE;

SELECT m.codigo, m.nombre, m.activo,
  COUNT(v.id) AS variantes_activas
FROM modelos_cfmoto m
LEFT JOIN variantes_cfmoto v ON v.modelo_id = m.id AND v.activo = TRUE
GROUP BY m.id, m.codigo, m.nombre, m.activo
ORDER BY m.nombre;

SELECT p.codigo, p.nombre, p.activo,
  GROUP_CONCAT(e.meses_desde_compra ORDER BY e.meses_desde_compra SEPARATOR ', ') AS meses_servicio
FROM planes_mantenimiento p
LEFT JOIN etapas_mantenimiento e ON e.plan_id = p.id
GROUP BY p.id, p.codigo, p.nombre, p.activo
ORDER BY p.nombre;

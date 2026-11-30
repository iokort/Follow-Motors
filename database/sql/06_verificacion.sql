USE follow_motors_v4_dev;
-- SOLO LECTURA. Debe reportar 20 tablas.
SELECT DATABASE() AS base_activa, VERSION() AS version_mysql;
SELECT COUNT(*) AS total_tablas FROM information_schema.tables
WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE';
SHOW TABLES;

-- Revisar roles, permisos y plan inicial.
SELECT COUNT(*) AS roles FROM roles;
SELECT COUNT(*) AS permisos FROM permisos;
SELECT rol_codigo, COUNT(*) AS permisos_asignados FROM roles_permisos
GROUP BY rol_codigo ORDER BY rol_codigo;
SELECT p.codigo, e.numero_etapa, e.meses_desde_compra,
       e.dias_aviso, p.meses_posteriores
FROM planes_mantenimiento p JOIN etapas_mantenimiento e ON e.plan_id = p.id
WHERE p.codigo = 'CFMOTO_2026_V1' ORDER BY e.numero_etapa;
SELECT e.numero_etapa, DATE_ADD(DATE('2026-01-15'), INTERVAL e.meses_desde_compra MONTH)
    AS fecha_programada
FROM etapas_mantenimiento e JOIN planes_mantenimiento p ON p.id = e.plan_id
WHERE p.codigo = 'CFMOTO_2026_V1' ORDER BY e.numero_etapa;

-- Estructura real de claves y restricciones.
SELECT table_name, constraint_name, constraint_type FROM information_schema.table_constraints
WHERE constraint_schema = DATABASE() ORDER BY table_name, constraint_type, constraint_name;
SELECT table_name, column_name, referenced_table_name, referenced_column_name
FROM information_schema.key_column_usage
WHERE table_schema = DATABASE() AND referenced_table_name IS NOT NULL
ORDER BY table_name, column_name;

-- Estas consultas de INCONSISTENCIAS deberian devolver CERO FILAS.
-- No reemplazan la validacion atomica en Application/Handlers.
-- Moto activa sin un propietario actual en su historial.
SELECT m.id AS motocicleta_sin_propietario_actual
FROM motocicletas m LEFT JOIN historial_propietarios h
 ON h.motocicleta_id=m.id AND h.fecha_fin IS NULL
WHERE m.estado='ACTIVA' AND h.id IS NULL;

-- Trabajo CFMOTO asociado a una cita de otra moto, o trabajo EXTERNO con moto del portal.
SELECT t.id AS trabajo_con_cita_incoherente
FROM trabajos t JOIN citas c ON c.id=t.cita_id
WHERE (c.tipo_motocicleta='CFMOTO'
       AND (t.motocicleta_id IS NULL OR t.motocicleta_id<>c.motocicleta_id))
   OR (c.tipo_motocicleta='EXTERNA' AND t.motocicleta_id IS NOT NULL);

-- Etapa de garantia perteneciente a otro plan.
SELECT t.id AS trabajo_con_etapa_de_otro_plan
FROM trabajos t JOIN motocicletas m ON m.id=t.motocicleta_id
JOIN etapas_mantenimiento e ON e.id=t.etapa_id
WHERE m.plan_id<>e.plan_id;

-- Decisiones de garantia con trabajo de otra moto.
SELECT d.id AS decision_garantia_incoherente
FROM decisiones_garantia d JOIN garantias g ON g.id=d.garantia_id
JOIN trabajos t ON t.id=d.trabajo_id
WHERE t.motocicleta_id IS NULL OR t.motocicleta_id<>g.motocicleta_id;

-- Resolucion de atraso sobre un trabajo que no es GARANTIA.
SELECT r.id AS resolucion_atraso_incoherente
FROM resoluciones_atraso r JOIN trabajos t ON t.id=r.trabajo_id
WHERE t.tipo<>'GARANTIA';

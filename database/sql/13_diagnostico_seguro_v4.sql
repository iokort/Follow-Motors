USE follow_motors_v4_dev;
-- SOLO CONSULTAS: este diagnostico no altera datos ni estructura.
-- Debe devolver 1 tanto para columna como para indice antes de usar el registro.
SELECT 'clientes.numero_cliente' AS comprobacion, COUNT(*) AS existe
FROM information_schema.columns
WHERE table_schema=DATABASE() AND table_name='clientes' AND column_name='numero_cliente';
SELECT 'uq_clientes_numero_cliente' AS comprobacion, COUNT(*) AS existe
FROM information_schema.statistics
WHERE table_schema=DATABASE() AND table_name='clientes'
  AND index_name='uq_clientes_numero_cliente';
-- Comprueba que haya modelos y variantes activos en MySQL (fotos no son registros).
SELECT COUNT(*) AS modelos_activos FROM modelos_cfmoto WHERE activo=TRUE;
SELECT COUNT(*) AS variantes_activas FROM variantes_cfmoto WHERE activo=TRUE;
-- Verifica que el plan tenga exactamente las etapas 1->3, 2->6 y 3->12.
SELECT p.codigo, p.nombre, p.activo,
       COUNT(e.id) AS total_etapas,
       SUM(e.numero_etapa=1 AND e.meses_desde_compra=3) AS etapa_1_correcta,
       SUM(e.numero_etapa=2 AND e.meses_desde_compra=6) AS etapa_2_correcta,
       SUM(e.numero_etapa=3 AND e.meses_desde_compra=12) AS etapa_3_correcta
FROM planes_mantenimiento p
LEFT JOIN etapas_mantenimiento e ON e.plan_id=p.id
GROUP BY p.id, p.codigo, p.nombre, p.activo;
-- Clientes sin motocicleta actual: diagnostico de posibles altas externas al flujo atomico.
SELECT c.id, c.nombre
FROM clientes c
LEFT JOIN historial_propietarios h ON h.cliente_id=c.id AND h.fecha_fin IS NULL
WHERE c.activo=TRUE AND h.id IS NULL LIMIT 25;

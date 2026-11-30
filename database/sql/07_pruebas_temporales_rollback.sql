USE follow_motors_v4_dev;
-- TEST TRANSACCIONAL OPCIONAL. Ejecutar solo DESPUES de instalar scripts 00..05.
-- Estos registros se insertan y despues se eliminan con ROLLBACK. No hay DDL.
START TRANSACTION;
SET @test_usuario=UUID();
SET @test_cliente=UUID();
SET @test_moto=UUID();
SET @test_historial=UUID();
SET @test_garantia=UUID();
SET @test_cita_externa=UUID();
SET @test_cita_cfmoto=UUID();
SET @test_trabajo_externo=UUID();
SET @test_trabajo_garantia=UUID();
SET @test_resolucion=UUID();
SET @test_modelo_codigo=CONCAT('TEST-', LEFT(REPLACE(@test_moto,'-',''),12));

-- Hash deliberadamente NO utilizable; la fila no sobrevive al ROLLBACK.
INSERT INTO usuarios (id, nombre, correo, hash_password)
VALUES (@test_usuario, 'Usuario temporal', CONCAT('test-',REPLACE(@test_usuario,'-',''),'@invalid.local'),
        'HASH_DE_PRUEBA_NO_UTILIZABLE');
INSERT INTO clientes (id, nombre, telefono, registrado_por)
VALUES (@test_cliente, 'Cliente temporal', '4420000000', @test_usuario);
INSERT INTO modelos_cfmoto (codigo,nombre)
VALUES (@test_modelo_codigo, 'Modelo temporal (solo test)');
SET @test_modelo_id=LAST_INSERT_ID();
INSERT INTO variantes_cfmoto (modelo_id, codigo, nombre)
VALUES (@test_modelo_id,'TEST','Variante temporal');
SET @test_variante_id=LAST_INSERT_ID();
INSERT INTO motocicletas
(id, modelo_id, variante_id, plan_id, vin, fecha_compra, origen, registrada_por)
SELECT @test_moto, @test_modelo_id, @test_variante_id, p.id,
 CONCAT('TEST',LEFT(REPLACE(@test_moto,'-',''),13)), DATE('2026-01-15'), 'FOLLOW_MOTORS', @test_usuario
FROM planes_mantenimiento p WHERE p.codigo='CFMOTO_2026_V1';
INSERT INTO historial_propietarios
(id,motocicleta_id,cliente_id,fecha_inicio,registrado_por)
VALUES (@test_historial,@test_moto,@test_cliente,'2026-01-15',@test_usuario);
INSERT INTO garantias (id,motocicleta_id,estado)
VALUES (@test_garantia,@test_moto,'VIGENTE');

INSERT INTO citas (id,tipo_motocicleta,motocicleta_id,inicio_local,motivo,registrada_por)
VALUES (@test_cita_cfmoto,'CFMOTO',@test_moto,'2026-05-01 09:00:00','Prueba cita CFMOTO',@test_usuario);
INSERT INTO citas
(id,tipo_motocicleta,marca_externa,modelo_externo,contacto_externo,inicio_local,motivo,registrada_por)
VALUES (@test_cita_externa,'EXTERNA','Marca temporal','Modelo temporal','Contacto temporal',
'2026-11-15 10:00:00','Prueba cita externa',@test_usuario);

-- Trabajo de moto externa: SIN motocleta_id y CON cita externa.
INSERT INTO trabajos
(id,motocicleta_id,cita_id,tipo,mecanico_id,fecha_realizacion,kilometraje_informativo,descripcion)
VALUES (@test_trabajo_externo,NULL,@test_cita_externa,'OTRO',@test_usuario,'2026-11-15',1200,
'Trabajo temporal para unidad externa');

INSERT INTO trabajos
(id,motocicleta_id,cita_id,tipo,etapa_id,mecanico_id,fecha_realizacion,
 kilometraje_informativo,descripcion)
SELECT @test_trabajo_garantia,@test_moto,@test_cita_cfmoto,'GARANTIA',e.id,
 @test_usuario,'2026-05-01',600,'Prueba temporal de servicio de garantia'
FROM etapas_mantenimiento e JOIN planes_mantenimiento p ON p.id=e.plan_id
WHERE p.codigo='CFMOTO_2026_V1' AND e.numero_etapa=1;

-- Se puede guardar decision del asesor antes de que el gerente valide el trabajo.
INSERT INTO resoluciones_atraso (id,trabajo_id,dias_atraso,decision,motivo,resuelta_por)
VALUES (@test_resolucion,@test_trabajo_garantia,16,'ACEPTAR',
 'Prueba temporal de tolerancia',@test_usuario);

INSERT INTO notificaciones_internas (id,destinatario_usuario_id,asunto,mensaje,evento)
VALUES (UUID(),@test_usuario,'Prueba','Notificacion temporal','PRUEBA');
SELECT (SELECT COUNT(*) FROM trabajos WHERE id IN (@test_trabajo_externo,@test_trabajo_garantia))
 AS trabajos_insertados_temporalmente,
 (SELECT COUNT(*) FROM citas WHERE id IN (@test_cita_externa,@test_cita_cfmoto))
 AS citas_insertadas_temporalmente;
ROLLBACK;
SELECT COUNT(*) AS trabajos_de_prueba_restantes FROM trabajos
WHERE id IN (@test_trabajo_externo,@test_trabajo_garantia);
SELECT COUNT(*) AS usuarios_de_prueba_restantes FROM usuarios WHERE id=@test_usuario;

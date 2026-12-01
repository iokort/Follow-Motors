USE follow_motors_v4_dev;
-- OPCIONAL: nombres de referencia extraidos de imagenes de la primera version web,
-- no es un catalogo oficial de producto y no debe ejecutarse sin revisar con la agencia.
-- No se incluye en INSTALAR_TODO.sql.
INSERT INTO modelos_cfmoto (codigo, nombre) VALUES
 ('450SR', '450 SR'),
 ('450MT', '450 MT'),
 ('250CLC', '250 CLC');

-- Solo para ilustrar la relacion modelo-variante. Reemplazar con variantes confirmadas.
INSERT INTO variantes_cfmoto (modelo_id, codigo, nombre)
SELECT id, 'GENERAL', 'Sin variante especificada' FROM modelos_cfmoto WHERE codigo='450SR';

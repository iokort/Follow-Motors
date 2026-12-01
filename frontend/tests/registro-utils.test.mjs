import test from 'node:test';
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { join, dirname } from 'node:path';
import { fechaMesesDespues, hoyEnAgencia } from '../src/app/shared/utilidades/fechas.ts';
import { claveModelo, FAMILIAS_MODELOS, FOTOGRAFIAS, fotoUnidad } from '../src/app/shared/datos/catalogo-visual.ts';


test('mantenimiento: sumar meses desde compra, sin avanzar desde el servicio anterior', () => {
  assert.equal(fechaMesesDespues('2026-01-31', 3), '2026-04-30');
  assert.equal(fechaMesesDespues('2026-01-31', 6), '2026-07-31');
  assert.equal(fechaMesesDespues('2026-01-31', 12), '2027-01-31');
  assert.equal(fechaMesesDespues('2024-01-31', 1), '2024-02-29');
});

test('fechas imposibles no generan vencimientos inventados', () => {
  for (const fecha of ['2026-02-31', '2026-00-01', '2026-13-01', 'sin-fecha', '1899-01-01']) {
    assert.equal(fechaMesesDespues(fecha, 3), '', fecha);
  }
  assert.match(hoyEnAgencia(), /^\d{4}-\d{2}-\d{2}$/);
});

test('catalogo visual: 24 modelos unicos en 5 familias', () => {
  assert.equal(FAMILIAS_MODELOS.length, 5);
  const claves = FAMILIAS_MODELOS.flatMap(f => f.modelos.map(m => m.codigo));
  assert.equal(claves.length, 24);
  assert.equal(new Set(claves).size, 24);
  assert.equal(claveModelo('450 SR-S'), '450SRS');
});

test('fotos: archivos existentes, sin duplicar referencias', () => {
  const root = join(dirname(fileURLToPath(import.meta.url)), '..', 'public');
  assert.equal(FOTOGRAFIAS.length, 50);
  assert.equal(new Set(FOTOGRAFIAS.map(f => f.url)).size, FOTOGRAFIAS.length);
  const codigos = new Set(FAMILIAS_MODELOS.flatMap(f => f.modelos.map(m => m.codigo)));
  for (const foto of FOTOGRAFIAS) {
    assert.ok(codigos.has(foto.codigoModelo), `Modelo de foto no catalogado: ${foto.codigoModelo}`);
    assert.ok(foto.url.startsWith('/images/motos/'));
    assert.ok(existsSync(join(root, foto.url.slice(1))), `Falta archivo: ${foto.url}`);
  }
});

test('foto de unidad: coincidencia exacta por modelo y variante, sin sustituir colores', () => {
  const foto = FOTOGRAFIAS.find(f => f.codigoModelo === '800NKADVANCED' && f.codigoVariante === 'GRIS');
  const moto = { codigoModelo:'800NKADVANCED', modelo:'800NK Advanced', codigoVariante:'GRIS', variante:'Gris' };
  assert.ok(foto);
  assert.equal(fotoUnidad(moto),foto.url);
  assert.equal(fotoUnidad({...moto, codigoVariante:null, variante:'grís'}),foto.url);
  assert.equal(fotoUnidad({...moto, codigoVariante:'DESCONOCIDO', variante:'Desconocido'}),'/images/logoFollowMotors.png');
  assert.equal(fotoUnidad({...moto, codigoVariante:null, variante:null}),'/images/logoFollowMotors.png');
});

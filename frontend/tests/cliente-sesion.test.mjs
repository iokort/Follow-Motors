import test from 'node:test';
import assert from 'node:assert/strict';
import { rutaInicio, puedeConsultarPanel, tieneAcceso } from '../src/app/core/services/ruta-sesion.ts';
const permisos = ['motocicletas.ver','trabajos.ver','garantias.ver'];
const sesion = (roles, p = permisos) => ({ id:'id', nombre:'Prueba', correo:'test@example.test', roles, permisos:p });
test('cliente entra al panel propio; gerente autorizado entra a clientes', () => {
  assert.equal(rutaInicio(sesion(['CLIENTE'])), '/cliente');
  assert.equal(rutaInicio(sesion(['GERENTE'])), '/inicio');
  assert.equal(rutaInicio(sesion(['GERENTE','CLIENTE'])), '/inicio');
  const gerente = [...permisos,'clientes.editar'];
  assert.equal(rutaInicio(sesion(['GERENTE'], gerente)), '/clientes');
  assert.equal(rutaInicio(sesion(['GERENTE','CLIENTE'], gerente)), '/clientes');
  assert.equal(rutaInicio(sesion(['MECANICO'], gerente)), '/inicio');
});
test('el enlace de panel requiere rol cliente y los permisos de consulta', () => {
  assert.equal(puedeConsultarPanel(sesion(['CLIENTE'])), true);
  assert.equal(puedeConsultarPanel(sesion(['GERENTE'])), false);
  assert.equal(puedeConsultarPanel(sesion(['CLIENTE'], ['motocicletas.ver'])), false);
  assert.equal(rutaInicio(sesion(['CLIENTE'], [])), '/cliente');
});

test('politica compartida exige todos los permisos y el rol cuando aplica', () => {
  assert.equal(tieneAcceso(null, null, []), false);
  assert.equal(tieneAcceso(sesion(['GERENTE'], ['agenda.ver']), 'GERENTE', ['agenda.ver']), true);
  assert.equal(tieneAcceso(sesion(['GERENTE'], ['agenda.ver']), 'MECANICO', ['agenda.ver']), false);
  assert.equal(tieneAcceso(sesion(['GERENTE'], ['agenda.ver']), 'GERENTE', ['agenda.ver','trabajos.ver']), false);
  assert.equal(tieneAcceso(sesion(['GERENTE'], ['agenda.ver']), null, ['agenda.ver']), true);
});

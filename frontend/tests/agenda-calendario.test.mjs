import test from 'node:test';
import assert from 'node:assert/strict';
import { calendarioMes, intervaloMes, desplazarMes, nivelCarga } from '../src/app/features/agenda/utilidades/agenda.ts';
import { sugerirUnidades } from '../src/app/features/clientes/utilidades/directorio.ts';
const cita=(dia,puntosCarga,estado='PROGRAMADA')=>({inicioLocal:`2026-12-${dia}T09:00:00`,puntosCarga,estado});
test('límites de carga: el tercer punto es verde, sexto rojo',()=>{
  assert.deepEqual([0,1,2,3,4,5,6,12].map(nivelCarga),['libre','tranquilo','tranquilo','tranquilo','moderado','moderado','saturado','saturado']);
});
test('calendario suma puntos, no número de citas; excluye canceladas',()=>{
  const c=calendarioMes('2026-12',[cita('01',3),cita('02',3),cita('02',2,'CONFIRMADA'),cita('03',3),cita('03',3,'REALIZADA'),cita('03',3,'CANCELADA'),cita('04',2,'CANCELADA')]);
  assert.equal(c.huecos.length,1);assert.equal(c.dias.length,31);
  assert.deepEqual(c.dias.slice(0,4).map(d=>[d.puntos,d.cantidad,d.nivel]),[[3,1,'tranquilo'],[5,2,'moderado'],[6,2,'saturado'],[0,0,'libre']]);
});
test('meses bisiestos, cambios de año y citas ajenas al mes',()=>{
  assert.deepEqual(intervaloMes('2028-02'),{desde:'2028-02-01',hasta:'2028-02-29'});
  assert.equal(intervaloMes('2027-02').hasta,'2027-02-28');
  assert.equal(desplazarMes('2026-12',1),'2027-01');assert.equal(desplazarMes('2027-01',-1),'2026-12');
  assert.equal(calendarioMes('2027-01',[cita('01',3)]).dias.every(d=>d.puntos===0),true);
});
const unidades=[{id:'a',cliente:'José Pérez',modelo:'800NK Advanced',vin:'LCEABC1234',numeroCliente:5,telefono:'4271234567'},{id:'b',cliente:'Ana López',modelo:'450MT',vin:'LCEDEF5678',numeroCliente:20,telefono:'4279876543'}];
test('autocompletado parcial, multi-palabra, acentos, FM y VIN',()=>{
  for(const q of ['jos','perez jose','FM-0005','abc123','800nk','4271234567','perez 800'])assert.equal(sugerirUnidades(unidades,q)[0]?.id,'a',q);
  assert.deepEqual(sugerirUnidades(unidades,'sin coincidencia'),[]);assert.deepEqual(sugerirUnidades(unidades,''),[]);
  assert.equal(sugerirUnidades(unidades,'LCE',1).length,1);
});

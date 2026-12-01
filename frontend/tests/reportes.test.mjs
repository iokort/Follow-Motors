import test from 'node:test';
import assert from 'node:assert/strict';
import {intervalo,contarTrabajos,porTipo,deTecnico,serieActividad} from '../src/app/features/reportes/utilidades/periodos.ts';
import {rutaInicio} from '../src/app/core/services/ruta-sesion.ts';
test('semana de lunes a domingo, incluso cruzando año',()=>{
 assert.deepEqual(intervalo('2027-01-01','semana'),{desde:'2026-12-28',hasta:'2027-01-03'});
});
test('quincenas 1-15 y 16 a fin de mes bisiesto',()=>{
 assert.deepEqual(intervalo('2028-02-15','quincena'),{desde:'2028-02-01',hasta:'2028-02-15'});
 assert.deepEqual(intervalo('2028-02-16','quincena'),{desde:'2028-02-16',hasta:'2028-02-29'});
});
test('mes y año calendario, fecha vacía',()=>{
 assert.deepEqual(intervalo('2026-11-26','mes'),{desde:'2026-11-01',hasta:'2026-11-30'});
 assert.deepEqual(intervalo('2028-04-02','anio'),{desde:'2028-01-01',hasta:'2028-12-31'});
 assert.deepEqual(intervalo('','mes'),{desde:'',hasta:''});
});
const actividad=[{tipo:'PRIMER_SERVICIO',estado:'APROBADO',mecanicoId:'A',entregada:true},{tipo:'SEGUNDO_SERVICIO',estado:'PENDIENTE',mecanicoId:'A',entregada:false},{tipo:'SEGUNDO_SERVICIO',estado:'APROBADO',mecanicoId:'B',entregada:false},{tipo:'CONSULTA',estado:'RECHAZADO',mecanicoId:'A',entregada:false}];
test('recuento por tipo y estado, sin confundir aprobaciones y entregas',()=>{
 assert.deepEqual(contarTrabajos(actividad),{total:4,aprobados:2,pendientes:1,devueltos:1,entregadas:1});
 assert.equal(porTipo(actividad).find(t=>t.tipo==='SEGUNDO_SERVICIO').total,2);
 assert.equal(porTipo(actividad).find(t=>t.tipo==='REPARACION').total,0);
 assert.equal(porTipo(actividad).find(t=>t.tipo==='CONSULTA').devueltos,1);
});
test('filtro de mecánico no mezcla técnicos y director llega a su panel',()=>{
 assert.equal(deTecnico(actividad,'a').length,3);
 assert.equal(deTecnico(actividad,'B').length,1);
 assert.equal(rutaInicio({roles:['DIRECTOR'],permisos:['reportes.ver']}),'/director');
 assert.equal(rutaInicio({roles:['DIRECTOR'],permisos:[]}),'/inicio');
});

test('serie de actividad incluye días y meses vacíos',()=>{
 const a=[{fecha:'2028-02-29'},{fecha:'2028-02-29'},{fecha:'2028-03-01'}];
 assert.deepEqual(serieActividad(a,'2028-02-28','2028-03-01').map(x=>x.total),[0,2,1]);
 assert.deepEqual(serieActividad(a,'2028-01-01','2028-12-31').map(x=>x.total),[0,2,1,0,0,0,0,0,0,0,0,0]);
});

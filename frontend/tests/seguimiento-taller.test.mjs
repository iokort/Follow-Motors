import test from 'node:test';
import assert from 'node:assert/strict';
import { ordenarEtapa, coincideUnidad, mensajeServicio } from '../src/app/features/clientes/utilidades/directorio.ts';
import { etiquetaServicio, fechaHoraCita } from '../src/app/features/cliente/utilidades/seguimiento.ts';
import { rutaInicio } from '../src/app/core/services/ruta-sesion.ts';
const s=(numero,fechaRecomendada,estado='PROGRAMADO',diasRestantes=10,extras={})=>({numero,fechaRecomendada,estado,diasRestantes,nombre:'Servicio '+numero,...extras});
const u=(id,servicios)=>({moto:{id,servicios,proximoServicio:servicios.find(s=>s.estado!=='REALIZADO'),estadoGarantia:'VIGENTE',modelo:'450NK',historial:[]}});
const c=(id,motos)=>({id,numeroCliente:1,nombre:'Cliente',motos});
test('orden global por vencimiento incluso con varias motos del mismo cliente',()=>{
 const lista=[c('a',[u('a1',[s(1,'2027-01-01')]),u('a2',[s(1,'2026-10-01','ATRASADO',-10)])]),c('b',[u('b1',[s(1,'2026-12-01')]),u('b2',[s(1,'2026-09-01','REALIZADO')])])];
 assert.deepEqual(ordenarEtapa(lista,1,'').map(c=>c.motos[0].moto.id),['a2','b1','a1']);
 assert.deepEqual(ordenarEtapa(lista,1,'REALIZADO').map(c=>c.motos[0].moto.id),['b2']);
 assert.equal(ordenarEtapa(lista,0,''),lista);
});
test('agendar no pierde estado de plazo; filtrar pendientes de validación y atrasos',()=>{
 const unidad=u('x',[s(2,'2026-10-01','AGENDADO',-10,{estadoPlazo:'ATRASADO',estadoCita:'CONFIRMADA',fechaCita:'2026-11-30T10:00:00'})]);
 assert.equal(coincideUnidad(unidad,'VIGENTE','ATRASADO'),true);
 assert.equal(ordenarEtapa([c('a',[unidad])],2,'ATRASADO').length,1);
 assert.equal(ordenarEtapa([c('a',[unidad])],2,'PENDIENTE_VALIDACION').length,0);
 assert.equal(etiquetaServicio(unidad.moto.proximoServicio),'Cita confirmada');
 assert.match(mensajeServicio(c('a',[unidad]),unidad),/2026-11-30 a las 10:00/);
 assert.equal(fechaHoraCita('2026-11-30T10:00:00'),'2026-11-30 · 10:00');
});
test('mecánico con permisos llega a agenda; gerente conserva prioridad',()=>{
 const sesion={roles:['MECANICO'],permisos:['agenda.ver','trabajos.registrar','trabajos.ver']};
 assert.equal(rutaInicio(sesion),'/mecanico');
 assert.equal(rutaInicio({...sesion,permisos:[]}),'/inicio');
 assert.equal(rutaInicio({...sesion,roles:['MECANICO','GERENTE'],permisos:[...sesion.permisos,'clientes.editar','motocicletas.ver']}),'/clientes');
});
test('trabajo enviado no se presenta como aprobado',()=>{
 const unidad=u('x',[s(1,'2026-10-01','PENDIENTE_VALIDACION',-10)]);
 assert.match(etiquetaServicio(unidad.moto.proximoServicio),/pendiente de validación/);
 assert.match(mensajeServicio(c('a',[unidad]),unidad),/pendiente de validación/);
 assert.equal(ordenarEtapa([c('a',[unidad])],1,'REALIZADO').length,0);
 assert.equal(etiquetaServicio(s(1,'2026-10-01','REQUIERE_CORRECCION')),'En revisión del taller');
});

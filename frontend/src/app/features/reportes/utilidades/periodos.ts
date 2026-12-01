import type { Periodo, Actividad } from '../modelos/reporte.model';
export const tiposServicio=[['PRIMER_SERVICIO','Primer servicio'],['SEGUNDO_SERVICIO','Segundo servicio'],['TERCER_SERVICIO','Tercer servicio'],['MANTENIMIENTO','Mantenimiento'],['REPARACION','Reparaciones'],['CONSULTA','Consultas / revisiones'],['GENERAL','General']] as const;
export function intervalo(fecha:string,periodo:Periodo):{desde:string;hasta:string}{
  const d=new Date(fecha+'T00:00:00Z');if(!fecha||isNaN(d.getTime()))return {desde:'',hasta:''};
  const a=d.getUTCFullYear(),m=d.getUTCMonth(),dia=d.getUTCDate();let inicio:Date,fin:Date;
  if(periodo==='semana'){inicio=new Date(d);inicio.setUTCDate(dia-(d.getUTCDay()+6)%7);fin=new Date(inicio);fin.setUTCDate(inicio.getUTCDate()+6);}
  else if(periodo==='quincena'){inicio=new Date(Date.UTC(a,m,dia<=15?1:16));fin=new Date(Date.UTC(a,dia<=15?m:m+1,dia<=15?15:0));}
  else if(periodo==='mes'){inicio=new Date(Date.UTC(a,m,1));fin=new Date(Date.UTC(a,m+1,0));}
  else{inicio=new Date(Date.UTC(a,0,1));fin=new Date(Date.UTC(a,11,31));}
  return {desde:inicio.toISOString().slice(0,10),hasta:fin.toISOString().slice(0,10)};
}
export function contarTrabajos(actividad:Actividad[]){return {total:actividad.length,aprobados:actividad.filter(a=>a.estado==='APROBADO').length,pendientes:actividad.filter(a=>a.estado==='PENDIENTE').length,devueltos:actividad.filter(a=>a.estado==='RECHAZADO').length,entregadas:actividad.filter(a=>a.entregada).length};}
export function porTipo(actividad:Actividad[]){return tiposServicio.map(([tipo,nombre])=>({tipo,nombre,...contarTrabajos(actividad.filter(a=>a.tipo===tipo))}));}
export function deTecnico(actividad:Actividad[],id:string){return id?actividad.filter(a=>a.mecanicoId.toLowerCase()===id.toLowerCase()):actividad;}

// La serie usa las fechas ISO del intervalo consultado, no la hora del navegador.
export function serieActividad(actividad:Actividad[],desde:string,hasta:string):{etiqueta:string;total:number}[]{
  if(!desde||!hasta)return [];
  const inicio=new Date(desde+'T00:00:00Z'),fin=new Date(hasta+'T00:00:00Z');
  if(!Number.isFinite(inicio.getTime())||!Number.isFinite(fin.getTime())||fin<inicio)return [];
  const mensual=(fin.getTime()-inicio.getTime())/86400000>31;
  const cuentas=new Map<string,number>();
  for(const a of actividad){if(a.fecha<desde||a.fecha>hasta)continue;const k=a.fecha.slice(0,mensual?7:10);cuentas.set(k,(cuentas.get(k)??0)+1);}
  const serie:{etiqueta:string;total:number}[]=[];const d=new Date(inicio);
  if(mensual)d.setUTCDate(1);
  while(d<=fin&&serie.length<366){const k=d.toISOString().slice(0,mensual?7:10);const etiqueta=mensual?d.toLocaleDateString('es-MX',{month:'short',timeZone:'UTC'}):k.slice(8,10)+'/'+k.slice(5,7);serie.push({etiqueta,total:cuentas.get(k)??0});if(mensual)d.setUTCMonth(d.getUTCMonth()+1);else d.setUTCDate(d.getUTCDate()+1);}
  return serie;
}

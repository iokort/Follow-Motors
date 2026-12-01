import type { FichaCliente, UnidadDirectorio } from '../modelos/directorio.model';
export function normalizar(s:string):string {return s.normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase().trim();}
export function numeroFM(n:number):string {return `FM-${String(n).padStart(4,'0')}`;}
export function coincideCliente(c:FichaCliente,t:string):boolean {
  const q=normalizar(t); if(!q) return true;
  const campos=[c.nombre,c.correo,c.telefono,c.correoAcceso,numeroFM(c.numeroCliente),String(c.numeroCliente),...c.motos.flatMap(u=>[u.moto.modelo,u.moto.variante,u.moto.vin])];
  return q.split(/\s+/).every(p=>campos.some(v=>normalizar(v??'').includes(p)));
}
export function coincideUnidad(u:UnidadDirectorio,g:string,s:string):boolean {
  return (!g||u.moto.estadoGarantia===g)&&(!s||(s==='CON_HISTORIAL'?u.moto.historial.length>0:s==='SIN_HISTORIAL'?u.moto.historial.length===0:(u.moto.proximoServicio?.estado===s||u.moto.proximoServicio?.estadoPlazo===s)));
}
export function servicioEtapa(u:UnidadDirectorio,etapa:number){return u.moto.servicios.find(s=>s.numero===etapa);}
export function ordenarEtapa(clientes:FichaCliente[],etapa:number,estado:string):FichaCliente[]{
  if(!etapa)return clientes;
  return clientes.flatMap(c=>c.motos.filter(u=>{
    const s=servicioEtapa(u,etapa);
    return !!s && (estado==='REALIZADO'?s.estado==='REALIZADO':s.estado!=='REALIZADO') && (!estado||estado==='REALIZADO'||estado==='ATRASADO'&&s.diasRestantes<0||estado==='PROXIMO'&&(s.estadoPlazo??s.estado)==='PROXIMO'||s.estado===estado||estado==='CON_HISTORIAL'&&u.moto.historial.length>0||estado==='SIN_HISTORIAL'&&u.moto.historial.length===0);
  }).map(u=>({...c,motos:[u]}))).sort((a,b)=>servicioEtapa(a.motos[0],etapa)!.fechaRecomendada.localeCompare(servicioEtapa(b.motos[0],etapa)!.fechaRecomendada)||a.numeroCliente-b.numeroCliente);
}
export function etiquetaGarantia(g:string):string {return ({VIGENTE:'Vigente',PENDIENTE_REVISION:'Pendiente de revisión',FINALIZADA:'Finalizada',INVALIDADA:'Invalidada',NO_RECONOCIDA:'No reconocida',SIN_REGISTRO:'Sin expediente'} as Record<string,string>)[g]??g;}
export function whatsappUrl(telefono:string|null,mensaje:string):string {
  const t=(telefono??'').trim(); let n=t.replace(/\D/g,'');
  if(!t.startsWith('+')&&n.length===10)n='52'+n;
  if(!/^[1-9][0-9]{7,14}$/.test(n)||(!t.startsWith('+')&&!/^52[0-9]{10}$/.test(n))) return '';
  return `https://wa.me/${n}?text=${encodeURIComponent(mensaje)}`;
}
export function mensajeServicio(c:FichaCliente,u:UnidadDirectorio):string {
  const m=u.moto; const saludo=`Hola, ${c.nombre}. Te saludamos de Follow Motors respecto a tu CFMOTO ${m.modelo}.`;
  if(m.estadoGarantia==='PENDIENTE_REVISION') return `${saludo} Tu garantía está pendiente de revisión. Podemos ayudarte a revisar tu expediente y agendar una visita.`;
  if(m.estadoGarantia!=='VIGENTE') return `${saludo} Estado de garantía: ${etiquetaGarantia(m.estadoGarantia)}. Puedes seguir realizando mantenimientos con nosotros. ¿Te gustaría agendar una visita?`;
  const s=m.proximoServicio;
  if(!s)return `${saludo} Los servicios del plan están registrados. ¿Deseas programar tu siguiente mantenimiento?`;
  if(s.estado==='PENDIENTE_VALIDACION')return `${saludo} Tu servicio está pendiente de validación por gerencia. Te avisaremos cuando quede confirmado.`;
  if(s.estado==='REQUIERE_CORRECCION')return `${saludo} Tu servicio está en revisión del taller.`;
  if(s.fechaCita)return `${saludo} Tu cita para ${s.nombre} está agendada el ${s.fechaCita.slice(0,10)} a las ${s.fechaCita.slice(11,16)}. Te esperamos.`;
  return `${saludo} ${s.estado==='ATRASADO'?'La fecha recomendada de tu servicio ha pasado.':'Tu siguiente servicio es '+s.nombre+'.'} Fecha recomendada: ${s.fechaRecomendada}. ¿Te gustaría programar tu visita?`;
}

// Búsqueda tolerante a acentos y palabras en cualquier orden; solo unidades autorizadas.
export function sugerirUnidades<T extends {cliente:string;modelo:string;vin:string;numeroCliente:number;telefono:string|null}>(unidades:T[],termino:string,limite=8):T[] {
  const q=normalizar(termino);if(!q)return [];
  const palabras=q.split(/\s+/);
  const candidatos=unidades.filter(u=>{
    const campos=[u.cliente,u.modelo,u.vin,numeroFM(u.numeroCliente),String(u.numeroCliente),u.telefono??''].map(normalizar);
    return palabras.every(p=>campos.some(c=>c.includes(p)));
  });
  const prioridad=(u:T)=>[u.cliente,u.modelo,u.vin,numeroFM(u.numeroCliente)].some(c=>normalizar(c).startsWith(q))?0:1;
  return candidatos.sort((a,b)=>prioridad(a)-prioridad(b)).slice(0,limite);
}

import type { Cita } from '../modelos/agenda.model';
export function sumarDias(fecha:string,dias:number):string {const d=new Date(`${fecha}T00:00:00Z`);d.setUTCDate(d.getUTCDate()+dias);return d.toISOString().slice(0,10);}
export function citaAbierta(c:Cita):boolean{return c.estado==='PROGRAMADA'||c.estado==='CONFIRMADA';}
export function horarioLocal(s:string):string{return s.slice(11,16);}
export function fechaLocal(s:string):string{return s.slice(0,10);}
export function rangoValido(desde:string,hasta:string):boolean{return /^\d{4}-\d{2}-\d{2}$/.test(desde)&&/^\d{4}-\d{2}-\d{2}$/.test(hasta)&&hasta>=desde&&Date.parse(hasta)-Date.parse(desde)<=92*86400000;}
export function agruparCitas(citas:Cita[]):{fecha:string;citas:Cita[]}[]{const grupos=new Map<string,Cita[]>();for(const c of [...citas].sort((a,b)=>a.inicioLocal.localeCompare(b.inicioLocal))){const fecha=fechaLocal(c.inicioLocal);if(!grupos.has(fecha))grupos.set(fecha,[]);grupos.get(fecha)!.push(c);}return [...grupos].map(([fecha,citas])=>({fecha,citas}));}

// La carga de una cita se calcula en el dominio .NET; aquí solo se agrega para mostrarla.
export function nivelCarga(puntos:number):'libre'|'tranquilo'|'moderado'|'saturado' {
  return puntos===0?'libre':puntos<=3?'tranquilo':puntos<=5?'moderado':'saturado';
}
export function intervaloMes(mes:string):{desde:string;hasta:string} {
  const [anio,numero]=mes.split('-').map(Number);
  return {desde:`${mes}-01`,hasta:new Date(Date.UTC(anio,numero,0)).toISOString().slice(0,10)};
}
export function desplazarMes(mes:string,paso:number):string {
  const [anio,numero]=mes.split('-').map(Number);
  return new Date(Date.UTC(anio,numero-1+paso,1)).toISOString().slice(0,7);
}
export function calendarioMes(mes:string,citas:Cita[]) {
  const {desde,hasta}=intervaloMes(mes);
  const carga=new Map<string,{puntos:number;cantidad:number}>();
  for(const cita of citas){
    if(cita.estado==='CANCELADA')continue;
    const fecha=fechaLocal(cita.inicioLocal);
    if(fecha<desde||fecha>hasta)continue;
    const dia=carga.get(fecha)??{puntos:0,cantidad:0};
    dia.puntos+=cita.puntosCarga;dia.cantidad++;carga.set(fecha,dia);
  }
  const huecos=(new Date(`${desde}T00:00:00Z`).getUTCDay()+6)%7;
  const dias=Array.from({length:Number(hasta.slice(8))},(_,i)=>{
    const fecha=sumarDias(desde,i), dato=carga.get(fecha)??{puntos:0,cantidad:0};
    return {fecha,numero:i+1,...dato,nivel:nivelCarga(dato.puntos)};
  });
  return {huecos:Array.from({length:huecos},(_,i)=>i),dias};
}

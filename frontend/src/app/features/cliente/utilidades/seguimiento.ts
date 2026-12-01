import type { ServicioCliente } from '../modelos/panel-cliente.model';
export function etiquetaServicio(s:ServicioCliente):string {
  const estados:Record<ServicioCliente['estado'],string>={REALIZADO:'Realizado y aprobado',ATRASADO:'Atrasado',PROXIMO:'Próximo a vencer',PROGRAMADO:'Pendiente de agendar',AGENDADO:s.estadoCita==='CONFIRMADA'?'Cita confirmada':'Cita agendada',PENDIENTE_VALIDACION:'Realizado por técnico · pendiente de validación',REQUIERE_CORRECCION:'En revisión del taller'};
  return estados[s.estado];
}
export function fechaHoraCita(fecha:string):string {return `${fecha.slice(0,10)} · ${fecha.slice(11,16)}`;}

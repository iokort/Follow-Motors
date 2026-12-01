import type { Sesion } from '../../features/autenticacion/models/sesion.model';

export function tieneAcceso(sesion: Sesion | null, rol: string | null, permisos: readonly string[]): boolean {
  return sesion !== null && (rol === null || sesion.roles.includes(rol)) && permisos.every(p => sesion.permisos.includes(p));
}

export function puedeConsultarPanel(sesion: Sesion): boolean {
  return tieneAcceso(sesion, 'CLIENTE', ['motocicletas.ver', 'trabajos.ver', 'garantias.ver']);
}

export function rutaInicio(sesion: Sesion): string {
  if (sesion.roles.includes('DIRECTOR')&&sesion.permisos.includes('reportes.ver')) return '/director';
  if (sesion.roles.length > 0 && sesion.roles.every(r => r === 'CLIENTE')) return '/cliente';
  if (!sesion.roles.includes('GERENTE') && sesion.roles.includes('MECANICO') && ['agenda.ver','trabajos.registrar','trabajos.ver'].every(p=>sesion.permisos.includes(p))) return '/mecanico';
  return sesion.roles.includes('GERENTE') && ['clientes.editar','motocicletas.ver'].every(p => sesion.permisos.includes(p)) ? '/clientes' : '/inicio';
}

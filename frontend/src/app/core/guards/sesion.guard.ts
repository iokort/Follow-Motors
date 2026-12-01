import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { rutaInicio } from '../services/ruta-sesion';
import { AutenticacionApiService } from '../services/autenticacion-api.service';

export const guardSesion: CanActivateFn = async () => {
  const autenticacion = inject(AutenticacionApiService);
  const enrutador = inject(Router);
  try {
    const sesion = await autenticacion.recuperarSesion();
    if (!sesion) return enrutador.parseUrl('/login');
    return rutaInicio(sesion) === '/cliente' ? enrutador.parseUrl('/cliente') : true;
  } catch {
    return enrutador.parseUrl('/login');
  }
};

// Mantiene los enlaces antiguos sin mostrar el dashboard al gerente autorizado.
export const guardInicio: CanActivateFn = async () => {
  const autenticacion = inject(AutenticacionApiService);
  const enrutador = inject(Router);
  const sesion = await autenticacion.recuperarSesion().catch(() => null);
  if (!sesion) return enrutador.parseUrl('/login');
  const ruta = rutaInicio(sesion);
  return ruta === '/inicio' ? true : enrutador.parseUrl(ruta);
};

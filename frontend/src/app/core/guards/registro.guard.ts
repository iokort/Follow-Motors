import { tieneAcceso } from '../services/ruta-sesion';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AutenticacionApiService } from '../services/autenticacion-api.service';

export const guardRegistro: CanActivateFn = async () => {
  const autenticacion = inject(AutenticacionApiService);
  const enrutador = inject(Router);
  const sesion = await autenticacion.recuperarSesion().catch(() => null);
  if (!sesion) return enrutador.parseUrl('/login');
  return tieneAcceso(sesion, null, ['clientes.registrar', 'motocicletas.registrar'])
    ? true : enrutador.parseUrl('/inicio');
};

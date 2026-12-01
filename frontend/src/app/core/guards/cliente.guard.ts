import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AutenticacionApiService } from '../services/autenticacion-api.service';

export const guardCliente: CanActivateFn = async () => {
  const api = inject(AutenticacionApiService);
  const router = inject(Router);
  const sesion = await api.recuperarSesion().catch(() => null);
  if (!sesion) return router.parseUrl('/login');
  return sesion.roles.includes('CLIENTE') ? true : router.parseUrl('/inicio');
};


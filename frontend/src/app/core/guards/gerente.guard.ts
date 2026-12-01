import { tieneAcceso } from '../services/ruta-sesion';
import { inject } from '@angular/core';
import { CanActivateFn,Router } from '@angular/router';
import { AutenticacionApiService } from '../services/autenticacion-api.service';
export const guardGerente:CanActivateFn=async(route)=>{
  const auth=inject(AutenticacionApiService);const router=inject(Router);const s=await auth.recuperarSesion().catch(()=>null);
  if(!s)return router.parseUrl('/login');
  const permisos: string[]=route.data['permisos']??[];
  return tieneAcceso(s, 'GERENTE', permisos)?true:router.parseUrl('/inicio');
};

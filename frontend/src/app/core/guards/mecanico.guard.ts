import { tieneAcceso } from '../services/ruta-sesion';
import { inject } from '@angular/core';
import { CanActivateFn,Router } from '@angular/router';
import { AutenticacionApiService } from '../services/autenticacion-api.service';
import { rutaInicio } from '../services/ruta-sesion';
export const guardMecanico:CanActivateFn=async()=>{
  const auth=inject(AutenticacionApiService),router=inject(Router);const s=await auth.recuperarSesion().catch(()=>null);
  if(!s)return router.parseUrl('/login');
  return tieneAcceso(s, 'MECANICO', ['agenda.ver','trabajos.registrar','trabajos.ver'])?true:router.parseUrl(rutaInicio(s));
};

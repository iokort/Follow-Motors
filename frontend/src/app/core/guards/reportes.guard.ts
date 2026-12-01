import { tieneAcceso } from '../services/ruta-sesion';
import {inject} from '@angular/core';
import {CanActivateFn,Router} from '@angular/router';
import {AutenticacionApiService} from '../services/autenticacion-api.service';
import {rutaInicio} from '../services/ruta-sesion';
export const guardReportes:CanActivateFn=async(route)=>{
  const auth=inject(AutenticacionApiService),router=inject(Router);const s=await auth.recuperarSesion().catch(()=>null);
  if(!s)return router.parseUrl('/login');
  const rol:string=route.data['rol'];return tieneAcceso(s, rol, ['reportes.ver'])?true:router.parseUrl(rutaInicio(s));
};

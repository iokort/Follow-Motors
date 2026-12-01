import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
@Injectable({providedIn:'root'})
export class ApiHttpService {
  private readonly http=inject(HttpClient);
  get<T>(url:string,params:Record<string,string>={}):Promise<T> {
    return firstValueFrom(this.http.get<T>(url,{params,withCredentials:true}));
  }
  async enviar<T>(metodo:'POST'|'PUT',url:string,datos:unknown):Promise<T> {
    const {token}=await this.get<{token:string}>('/api/auth/csrf');
    return firstValueFrom(this.http.request<T>(metodo,url,{body:datos,withCredentials:true,headers:new HttpHeaders({'X-CSRF-TOKEN':token})}));
  }
}
export function mensajeApi(e:unknown):string {
  if(e instanceof HttpErrorResponse) {
    if(e.status===0) return 'No hay conexión con la API. Comprueba el backend.';
    if(e.status===401) return 'La sesión expiró. Inicia sesión nuevamente.';
    if(e.status===403) return 'Tu cuenta no tiene permiso para esta operación.';
    return typeof e.error?.mensaje==='string'?e.error.mensaje:`Error HTTP ${e.status}.`;
  }
  return 'No se pudo completar la operación.';
}

import { inject, Injectable } from '@angular/core';
import { ApiHttpService } from '../../../core/services/api-http.service';
import type { Cita } from '../../agenda/modelos/agenda.model';
import type { CompletarTrabajo,CrearMecanico,ValidarTrabajo } from '../modelos/taller.model';
@Injectable({providedIn:'root'})
export class TallerApiService {
  private readonly http=inject(ApiHttpService);
  agenda(desde:string,hasta:string){return this.http.get<Cita[]>('/api/taller/agenda',{desde,hasta});}
  pendientes(){return this.http.get<Cita[]>('/api/taller/pendientes');}
  completar(id:string,datos:CompletarTrabajo){return this.http.enviar<string>('POST',`/api/taller/citas/${id}/completar`,datos);}
  validar(id:string,datos:ValidarTrabajo){return this.http.enviar<string>('PUT',`/api/taller/trabajos/${id}/validar`,datos);}
  evidencia(id:string,gerente:boolean){return this.http.get<{foto:string|null}>(`/api/taller/trabajos/${id}/${gerente?'evidencia':'mi-evidencia'}`);}
  entregar(id:string){return this.http.enviar<string>('POST',`/api/taller/trabajos/${id}/entregar`,{});}
  crearMecanico(datos:CrearMecanico){return this.http.enviar<string>('POST','/api/taller/mecanicos',datos);}
}

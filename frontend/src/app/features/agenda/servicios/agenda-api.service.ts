import { inject, Injectable } from '@angular/core';
import { ApiHttpService } from '../../../core/services/api-http.service';
import { CambiarCita,Cita,NuevaCita,UnidadAgenda } from '../modelos/agenda.model';
@Injectable({providedIn:'root'})
export class AgendaApiService {
  private readonly http=inject(ApiHttpService);
  listar(desde:string,hasta:string):Promise<Cita[]>{return this.http.get('/api/agenda',{desde,hasta});}
  unidades():Promise<UnidadAgenda[]>{return this.http.get('/api/agenda/unidades');}
  crear(d:NuevaCita):Promise<string>{return this.http.enviar('POST','/api/agenda',d);}
  cambiar(id:string,d:CambiarCita):Promise<string>{return this.http.enviar('PUT',`/api/agenda/${id}`,d);}
}

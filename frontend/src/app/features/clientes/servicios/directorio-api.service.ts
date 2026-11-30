import { inject, Injectable } from '@angular/core';
import { ApiHttpService } from '../../../core/services/api-http.service';
import { EditarCliente, EditarMoto, FichaCliente, ServicioTaller, Tecnico } from '../modelos/directorio.model';
@Injectable({providedIn:'root'})
export class DirectorioApiService {
  private readonly http=inject(ApiHttpService);
  listar():Promise<FichaCliente[]> {return this.http.get('/api/clientes');}
  tecnicos():Promise<Tecnico[]> {return this.http.get('/api/clientes/tecnicos');}
  editarCliente(id:string,d:EditarCliente):Promise<string> {return this.http.enviar('PUT',`/api/clientes/${id}`,d);}
  editarMoto(cliente:string,moto:string,d:EditarMoto):Promise<string> {return this.http.enviar('PUT',`/api/clientes/${cliente}/motos/${moto}`,d);}
  servicio(cliente:string,moto:string,d:ServicioTaller):Promise<string> {return this.http.enviar('POST',`/api/clientes/${cliente}/motos/${moto}/servicios`,d);}
}

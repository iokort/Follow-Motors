import {inject, Injectable} from '@angular/core';
import {ApiHttpService} from '../../../core/services/api-http.service';
import type {Reporte} from '../modelos/reporte.model';
@Injectable({providedIn:'root'})
export class ReportesApiService{
  private readonly http=inject(ApiHttpService);
  obtener(mios:boolean,desde:string,hasta:string){return this.http.get<Reporte>(`/api/reportes/${mios?'mios':'general'}`,{desde,hasta});}
}

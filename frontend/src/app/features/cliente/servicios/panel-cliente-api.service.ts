import { inject, Injectable } from '@angular/core';
import { ApiHttpService } from '../../../core/services/api-http.service';
import { PanelCliente } from '../modelos/panel-cliente.model';

@Injectable({ providedIn: 'root' })
export class PanelClienteApiService {
  private readonly http = inject(ApiHttpService);
  obtenerPanel(): Promise<PanelCliente> {
    return this.http.get<PanelCliente>('/api/cliente/panel');
  }
}

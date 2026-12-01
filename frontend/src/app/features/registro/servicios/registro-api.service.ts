import { inject, Injectable } from '@angular/core';
import { ApiHttpService } from '../../../core/services/api-http.service';
import { CatalogoRegistro, ClienteEncontrado, RegistroConfirmado, SolicitudRegistro } from '../modelos/registro.model';

// Adaptador HTTP del módulo; transporte y CSRF se comparten en Core.
@Injectable({ providedIn: 'root' })
export class RegistroApiService {
  private readonly http = inject(ApiHttpService);

  obtenerCatalogo(): Promise<CatalogoRegistro> {
    return this.http.get<CatalogoRegistro>('/api/registro/catalogo');
  }
  buscarClientes(termino: string): Promise<ClienteEncontrado[]> {
    return this.http.get<ClienteEncontrado[]>('/api/registro/clientes', { termino });
  }
  activarCuenta(clienteId: string, correo: string, contrasena: string): Promise<string> {
    return this.http.enviar<string>('POST', `/api/registro/clientes/${encodeURIComponent(clienteId)}/cuenta`, { correo, contrasena });
  }
  guardar(solicitud: SolicitudRegistro): Promise<RegistroConfirmado> {
    return this.http.enviar<RegistroConfirmado>('POST', '/api/registro', solicitud);
  }
}

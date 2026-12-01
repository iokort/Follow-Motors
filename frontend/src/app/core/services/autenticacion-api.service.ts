import { inject, Injectable, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ApiHttpService } from './api-http.service';
import { Credenciales, Sesion } from '../../features/autenticacion/models/sesion.model';

@Injectable({ providedIn: 'root' })
export class AutenticacionApiService {
  private readonly http = inject(ApiHttpService);
  readonly sesion = signal<Sesion | null>(null);

  async iniciarSesion(credenciales: Credenciales): Promise<Sesion> {
    const sesion = await this.http.enviar<Sesion>('POST', '/api/auth/login', credenciales);
    this.sesion.set(sesion);
    return sesion;
  }
  async recuperarSesion(): Promise<Sesion | null> {
    try {
      const sesion = await this.http.get<Sesion>('/api/auth/sesion');
      this.sesion.set(sesion);
      return sesion;
    } catch (error) {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        this.sesion.set(null);
        return null;
      }
      throw error;
    }
  }
  async cerrarSesion(): Promise<void> {
    await this.http.enviar<void>('POST', '/api/auth/logout', {});
    this.sesion.set(null);
  }
}

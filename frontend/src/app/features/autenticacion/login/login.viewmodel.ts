import { inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { rutaInicio } from '../../../core/services/ruta-sesion';
import { HttpErrorResponse } from '@angular/common/http';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';

@Injectable()
export class LoginViewModel {
  private readonly autenticacion = inject(AutenticacionApiService);
  private readonly enrutador = inject(Router);

  readonly correo = signal('');
  readonly contrasena = signal('');
  readonly cargando = signal(false);
  readonly mensajeError = signal('');

  async iniciarSesion(): Promise<void> {
    if (this.cargando()) return;
    this.mensajeError.set('');
    const correo = this.correo().trim().toLowerCase();
    if (!correo || !this.contrasena()) {
      this.mensajeError.set('Completa el correo electrónico y la contraseña.');
      return;
    }

    this.cargando.set(true);
    try {
      const sesion = await this.autenticacion.iniciarSesion({ correo, contrasena: this.contrasena() });
      this.contrasena.set('');
      await this.enrutador.navigateByUrl(rutaInicio(sesion));
    } catch (error) {
      if (error instanceof HttpErrorResponse) {
        if (error.status === 0) {
          this.mensajeError.set('No hay conexión con el backend. Comprueba que C# está ejecutándose.');
        } else if (error.status === 429) {
          this.mensajeError.set('Demasiados intentos. Intenta de nuevo en un minuto.');
        } else if (error.status >= 500) {
          this.mensajeError.set('El servidor no pudo procesar la solicitud.');
        } else {
          this.mensajeError.set(error.error?.mensaje ?? 'No se pudo iniciar sesión.');
        }
      } else {
        this.mensajeError.set('No se pudo completar el inicio de sesión.');
      }
    } finally {
      this.cargando.set(false);
    }
  }
}

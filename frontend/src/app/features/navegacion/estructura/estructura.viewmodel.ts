import { computed, inject, Injectable, signal } from '@angular/core';
import { puedeConsultarPanel, rutaInicio, tieneAcceso } from '../../../core/services/ruta-sesion';
import { Router } from '@angular/router';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';

@Injectable()
export class EstructuraViewModel {
  private readonly autenticacion = inject(AutenticacionApiService);
  private readonly router = inject(Router);
  readonly sesion = this.autenticacion.sesion;
  readonly tienePanelCliente = computed(() => {
    const sesion = this.sesion();
    return sesion !== null && puedeConsultarPanel(sesion);
  });
  readonly muestraInicio = computed(() => { const s = this.sesion(); return s !== null && rutaInicio(s) === '/inicio'; });
  readonly menuAbierto = signal(false);
  readonly saliendo = signal(false);
  readonly errorSalida = signal('');

  tieneAcceso(rol: string | null, permisos: readonly string[]): boolean { return tieneAcceso(this.sesion(), rol, permisos); }

  alternarMenu(): void { this.menuAbierto.update(abierto => !abierto); }
  cerrarMenu(): void { this.menuAbierto.set(false); }

  async cerrarSesion(): Promise<void> {
    if (this.saliendo()) return;
    this.saliendo.set(true);
    this.errorSalida.set('');
    try {
      await this.autenticacion.cerrarSesion();
      await this.router.navigateByUrl('/login');
    } catch {
      this.errorSalida.set('No se pudo cerrar la sesion. Intenta nuevamente.');
    } finally {
      this.saliendo.set(false);
    }
  }
}

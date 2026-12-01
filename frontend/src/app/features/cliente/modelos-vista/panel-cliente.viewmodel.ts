import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';
import { PanelClienteApiService } from '../servicios/panel-cliente-api.service';
import { MotoCliente, PanelCliente, ServicioCliente } from '../modelos/panel-cliente.model';
import { fotoUnidad } from '../../../shared/datos/catalogo-visual';
import { etiquetaServicio,fechaHoraCita } from '../utilidades/seguimiento';

@Injectable()
export class PanelClienteViewModel {
  private readonly api = inject(PanelClienteApiService);
  private readonly autenticacion = inject(AutenticacionApiService);
  private readonly router = inject(Router);
  readonly sesion = this.autenticacion.sesion;
  readonly datos = signal<PanelCliente | null>(null);
  readonly cargando = signal(false);
  readonly error = signal('');
  readonly errorSalida = signal('');
  readonly saliendo = signal(false);
  readonly nombre = computed(() => this.datos()?.perfil?.nombre ?? this.sesion()?.nombre ?? 'Cliente');
  readonly numeroCliente = computed(() => {
    const numero = this.datos()?.perfil?.numeroCliente;
    return numero == null ? 'Sin ficha vinculada' : `FM-${String(numero).padStart(4, '0')}`;
  });
  readonly esPersonal = computed(() => this.sesion()?.roles.some(r => r !== 'CLIENTE') ?? false);

  readonly fechaHoraCita=fechaHoraCita;
  async cargar(silencioso=false): Promise<void> {
    if (this.cargando() || this.saliendo()) return;
    this.cargando.set(true);
    this.error.set('');
    if(!silencioso)this.datos.set(null);
    try { this.datos.set(await this.api.obtenerPanel()); }
    catch (e) {
      if (e instanceof HttpErrorResponse && e.status === 401) {
        this.autenticacion.sesion.set(null);
        await this.router.navigateByUrl('/login');
      } else {
        this.error.set(e instanceof HttpErrorResponse && e.status === 403
          ? 'Tu cuenta no tiene permiso para consultar este panel.'
          : 'No se pudieron cargar tus motocicletas. Comprueba la conexión e intenta de nuevo.');
      }
    } finally { this.cargando.set(false); }
  }

  async cerrarSesion(): Promise<void> {
    if (this.saliendo()) return;
    this.saliendo.set(true);
    this.errorSalida.set('');
    try {
      await this.autenticacion.cerrarSesion();
      this.datos.set(null);
      await this.router.navigateByUrl('/login');
    } catch { this.errorSalida.set('No se pudo cerrar la sesión. Intenta nuevamente.'); }
    finally { this.saliendo.set(false); }
  }

  foto(moto: MotoCliente): string { return fotoUnidad(moto); }

  fecha(fecha: string): string {
    return new Intl.DateTimeFormat('es-MX', { day: '2-digit', month: 'short', year: 'numeric', timeZone: 'UTC' })
      .format(new Date(`${fecha}T00:00:00Z`));
  }
  km(valor: number): string { return `${valor.toLocaleString('es-MX')} km`; }
  garantia(estado: string): string {
    const nombres: Record<string, string> = { VIGENTE: 'Vigente', PENDIENTE_REVISION: 'Pendiente de revisión',
      INVALIDADA: 'Invalidada', FINALIZADA: 'Finalizada', NO_RECONOCIDA: 'No reconocida', SIN_REGISTRO: 'Sin registro' };
    return nombres[estado] ?? 'Sin información';
  }
  estadoServicio(servicio: ServicioCliente): string {
    return etiquetaServicio(servicio);
  }
  tiempo(servicio: ServicioCliente): string {
    if (servicio.estado === 'REALIZADO') return 'Servicio confirmado';
    if (servicio.diasRestantes === 0) return 'Vence hoy';
    const dias = Math.abs(servicio.diasRestantes);
    return servicio.diasRestantes < 0 ? `${dias} día(s) de atraso` : `${dias} día(s) restantes`;
  }
  procedencia(moto: MotoCliente): string {
    return moto.origen === 'FOLLOW_MOTORS' ? 'Agencia CFMOTO SJR' : moto.agenciaOrigen ?? 'Otra agencia CFMOTO';
  }
}

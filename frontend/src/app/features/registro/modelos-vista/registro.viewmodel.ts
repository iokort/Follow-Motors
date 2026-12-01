import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';
import { FOTOGRAFIAS, FAMILIAS_MODELOS, claveModelo, ModeloReferencia } from '../../../shared/datos/catalogo-visual';
import { RegistroApiService } from '../servicios/registro-api.service';
import { fechaMesesDespues, hoyEnAgencia } from '../../../shared/utilidades/fechas';
import { CatalogoRegistro, ClienteEncontrado, Modelo, SolicitudRegistro } from '../modelos/registro.model';

type ModoCliente = 'nuevo' | 'existente';

@Injectable()
export class RegistroViewModel {
  private readonly api = inject(RegistroApiService);
  private readonly sesion = inject(AutenticacionApiService);

  readonly puedeCrearCuenta = computed(() => this.sesion.sesion()?.permisos.includes('usuarios.crear') ?? false);
  readonly modo = signal<ModoCliente>('nuevo');
  readonly termino = signal('');
  readonly clientes = signal<ClienteEncontrado[]>([]);
  readonly seleccionado = signal<ClienteEncontrado | null>(null);
  readonly nombre = signal('');
  readonly apellidos = signal('');
  readonly telefono = signal('');
  readonly correo = signal('');
  readonly crearCuenta = signal(false);
  readonly contrasena = signal('');
  readonly confirmacion = signal('');
  readonly correoAcceso = signal('');
  readonly claveAcceso = signal('');
  readonly confirmarAcceso = signal('');
  readonly activando = signal(false);
  readonly mensajeCuenta = signal('');
  readonly vin = signal('');
  readonly fechaCompra = signal(hoyEnAgencia());
  // PRINCIPAL significa agencia CFMOTO SJR. El valor se conserva por compatibilidad HTTP/BD V4.
  readonly origen = signal<'PRINCIPAL' | 'OTRA_AGENCIA'>('PRINCIPAL');
  readonly agencia = signal('');
  readonly soloTaller = signal(false);
  readonly familiaSeleccionada = signal('');
  readonly codigoModeloSeleccionado = signal('');
  readonly modeloId = signal<number | null>(null);
  readonly varianteId = signal<number | null>(null);
  readonly planId = signal<number | null>(null);
  readonly fotoActiva = signal('');
  readonly fotoSeleccionada = signal('');
  readonly catalogo = signal<CatalogoRegistro>({ modelos: [], planes: [] });
  readonly cargando = signal(false);
  readonly buscando = signal(false);
  readonly busquedaRealizada = signal(false);
  readonly guardando = signal(false);
  readonly error = signal('');
  readonly exito = signal('');

  readonly familias = FAMILIAS_MODELOS;
  readonly modelosDeFamilia = computed(() =>
    this.familias.find(f => f.nombre === this.familiaSeleccionada())?.modelos ?? []);

  // Une la galeria de referencia a los modelos habilitados en MySQL. Nunca inventa IDs.
  readonly modelo = computed<Modelo | undefined>(() => this.catalogo().modelos.find(m =>
    claveModelo(m.codigo) === this.codigoModeloSeleccionado() ||
    claveModelo(m.nombre) === this.codigoModeloSeleccionado()));
  readonly modeloSeleccionadoNombre = computed(() => this.modelosDeFamilia()
    .find(m => m.codigo === this.codigoModeloSeleccionado())?.nombre ?? '');
  readonly fotosDelModelo = computed(() => FOTOGRAFIAS.filter(f =>
    claveModelo(f.codigoModelo) === this.codigoModeloSeleccionado()));
  readonly modelosVisuales = computed(() => this.modelosDeFamilia().map(referencia => ({
    ...referencia,
    foto: FOTOGRAFIAS.find(f => claveModelo(f.codigoModelo) === referencia.codigo)?.url ?? '',
    disponible: this.existeEnCatalogo(referencia)
  })));
  readonly variantesSinFotografia = computed(() => (this.modelo()?.variantes ?? []).filter(variante =>
    !this.fotosDelModelo().some(f => this.correspondeVariante(f.codigoVariante, f.color, variante.codigo, variante.nombre))));
  readonly varianteActiva = computed(() => this.modelo()?.variantes.find(v => v.id === this.varianteId()));
  readonly plan = computed(() => this.catalogo().planes.find(p => p.id === this.planId()));
  readonly vencimientos = computed(() => (this.plan()?.etapas ?? []).map(etapa => ({
    ...etapa, fecha: fechaMesesDespues(this.fechaCompra(), etapa.mesesDesdeCompra)
  })));
  // Mismo criterio para el boton y la ayuda visible; la API valida de nuevo.
  readonly motivoBloqueo = computed(() => this.validarFormulario());
  readonly listo = computed(() => this.motivoBloqueo() === '');

  numeroVisible(numero: number): string { return String(numero).padStart(4, '0'); }

  async iniciar(): Promise<void> {
    this.crearCuenta.set(this.puedeCrearCuenta());
    this.cargando.set(true);
    try {
      const catalogo = await this.api.obtenerCatalogo();
      this.catalogo.set(catalogo);
      this.planId.set(catalogo.planes.find(p => this.planTieneEtapasEsperadas(p.etapas))?.id ?? null);
    } catch (e) { this.error.set(this.mensajeError(e)); }
    finally { this.cargando.set(false); }
  }

  cambiarModo(modo: ModoCliente): void {
    if (this.activando()) return;
    this.modo.set(modo);
    this.seleccionado.set(null);
    this.clientes.set([]);
    this.busquedaRealizada.set(false);
    this.error.set('');
    this.exito.set('');
    this.crearCuenta.set(modo === 'nuevo' && this.puedeCrearCuenta());
    this.reiniciarCuenta();
    this.contrasena.set('');
    this.confirmacion.set('');
  }

  async buscar(): Promise<void> {
    if (this.buscando() || this.activando() || this.guardando()) return;
    this.reiniciarCuenta();
    this.error.set('');
    this.clientes.set([]);
    this.seleccionado.set(null);
    this.busquedaRealizada.set(false);
    if (!this.termino().trim()) { this.error.set('Escribe correo o numero de cliente.'); return; }
    this.buscando.set(true);
    try { this.clientes.set(await this.api.buscarClientes(this.termino().trim())); this.busquedaRealizada.set(true); }
    catch (e) { this.error.set(this.mensajeError(e)); }
    finally { this.buscando.set(false); }
  }

  seleccionarCliente(cliente: ClienteEncontrado): void {
    if (this.activando() || this.guardando()) return;
    this.seleccionado.set(cliente);
    this.reiniciarCuenta();
    this.correoAcceso.set(cliente.correo ?? '');
    this.error.set('');
  }

  async activarCuenta(): Promise<void> {
    const cliente = this.seleccionado();
    if (this.activando() || this.guardando() || this.modo() !== 'existente' ||
      !this.puedeCrearCuenta() || !cliente || cliente.tieneCuenta) return;
    this.mensajeCuenta.set('');
    this.error.set('');
    const correo = this.correoAcceso().trim().toLowerCase();
    if (correo.length > 254 || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo)) {
      this.error.set('Introduce un correo de acceso válido.'); return;
    }
    if (this.claveAcceso().length < 12 || this.claveAcceso().length > 128 ||
      this.claveAcceso() !== this.confirmarAcceso()) {
      this.error.set('Comprueba la contraseña y su confirmación (12 a 128 caracteres).'); return;
    }
    this.activando.set(true);
    try {
      await this.api.activarCuenta(cliente.id, correo, this.claveAcceso());
      const actualizado = { ...cliente, tieneCuenta: true };
      this.seleccionado.set(actualizado);
      this.clientes.update(lista => lista.map(c => c.id === cliente.id ? actualizado : c));
      this.mensajeCuenta.set(`Cuenta habilitada. El cliente ya puede iniciar sesión con ${correo}.`);
    } catch (e) { this.error.set(this.mensajeError(e)); }
    finally { this.claveAcceso.set(''); this.confirmarAcceso.set(''); this.activando.set(false); }
  }

  private reiniciarCuenta(): void {
    this.correoAcceso.set(''); this.claveAcceso.set(''); this.confirmarAcceso.set(''); this.mensajeCuenta.set('');
  }

  seleccionarFamilia(nombre: string): void {
    this.familiaSeleccionada.set(nombre);
    this.codigoModeloSeleccionado.set('');
    this.modeloId.set(null);
    this.varianteId.set(null);
    this.fotoActiva.set('');
    this.fotoSeleccionada.set('');
  }

  seleccionarModeloPorCodigo(codigo: string): void {
    this.codigoModeloSeleccionado.set(codigo);
    this.modeloId.set(this.modelo()?.id ?? null);
    this.varianteId.set(null);
    // La primera imagen es solo vista previa. El color se selecciona explicitamente.
    this.fotoActiva.set(this.fotosDelModelo()[0]?.url ?? '');
    this.fotoSeleccionada.set('');
  }

  seleccionarFoto(url: string, codigoVariante: string): void {
    this.fotoActiva.set(url);
    this.fotoSeleccionada.set(url);
    const variante = this.modelo()?.variantes.find(v =>
      this.correspondeVariante(codigoVariante, '', v.codigo, v.nombre));
    this.varianteId.set(variante?.id ?? null);
  }

  seleccionarVariante(id: number): void {
    this.varianteId.set(id);
    const variante = this.modelo()?.variantes.find(v => v.id === id);
    const foto = this.fotosDelModelo().find(f => variante &&
      this.correspondeVariante(f.codigoVariante, f.color, variante.codigo, variante.nombre));
    this.fotoActiva.set(foto?.url ?? '');
    this.fotoSeleccionada.set(foto?.url ?? '');
  }

  fotoRegistrable(codigoVariante: string): boolean {
    return !!this.modelo()?.variantes.find(v =>
      this.correspondeVariante(codigoVariante, '', v.codigo, v.nombre));
  }

  async guardar(): Promise<void> {
    if (this.guardando() || this.activando()) return;
    this.error.set(''); this.exito.set('');
    const error = this.validarFormulario();
    if (error) { this.error.set(error); return; }
    this.guardando.set(true);
    try {
      const confirmado = await this.api.guardar(this.crearSolicitud());
      this.exito.set(`Registro guardado. Cliente FM-${String(confirmado.numeroCliente).padStart(4, '0')}, VIN ${confirmado.vin}. Garantía: ${confirmado.estadoGarantia}.${confirmado.cuentaCreada ? ' Cuenta de acceso creada: el cliente ya puede iniciar sesión.' : ''}`);
      this.limpiarDespuesDeGuardar();
    } catch (e) { this.error.set(this.mensajeError(e)); }
    finally { this.guardando.set(false); }
  }

  limpiar(): void {
    this.cambiarModo('nuevo');
    this.termino.set(''); this.nombre.set(''); this.apellidos.set('');
    this.telefono.set(''); this.correo.set(''); this.vin.set('');
    this.fechaCompra.set(hoyEnAgencia()); this.origen.set('PRINCIPAL'); this.agencia.set(''); this.soloTaller.set(false);
    this.seleccionarFamilia('');
  }

  private existeEnCatalogo(referencia: ModeloReferencia): boolean {
    return this.catalogo().modelos.some(m => claveModelo(m.codigo) === referencia.codigo ||
      claveModelo(m.nombre) === referencia.codigo);
  }

  private correspondeVariante(codigoFoto: string, colorFoto: string, codigo: string, nombre: string): boolean {
    const claves = [claveModelo(codigo), claveModelo(nombre)];
    return claves.includes(claveModelo(codigoFoto)) ||
      (colorFoto !== '' && claves.includes(claveModelo(colorFoto)));
  }

  private planTieneEtapasEsperadas(etapas: CatalogoRegistro['planes'][number]['etapas']): boolean {
    const orden = [...etapas].sort((a, b) => a.numeroEtapa - b.numeroEtapa);
    return orden.length === 3 && orden.every((e, indice) =>
      e.numeroEtapa === indice + 1 && e.mesesDesdeCompra === [3, 6, 12][indice]);
  }

  private validarFormulario(): string {
    if (this.modo() === 'existente' && !this.seleccionado())
      return 'Selecciona un cliente de los resultados.';
    if (this.modo() === 'nuevo') {
      const nombre = this.nombre().trim();
      const apellidos = this.apellidos().trim();
      const correo = this.correo().trim();
      const telefono = this.telefono().trim();
      if (!nombre || !apellidos || !correo || !telefono)
        return 'Completa todos los datos del cliente.';
      if (`${nombre} ${apellidos}`.length > 150)
        return 'El nombre completo no debe superar 150 caracteres.';
      if (correo.length > 254 || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo))
        return 'Introduce un correo de contacto valido.';
      if (!/^[+0-9 ()-]{8,25}$/.test(telefono))
        return 'Introduce un telefono valido.';
    }
    if (this.crearCuenta() && (!this.puedeCrearCuenta() || this.modo() !== 'nuevo' ||
      this.contrasena().length < 12 || this.contrasena().length > 128 ||
      this.contrasena() !== this.confirmacion()))
      return 'Comprueba la contrasena y la confirmacion (12 a 128 caracteres).';

    if (!/^[A-Z0-9-]{8,32}$/.test(this.vin().trim().toUpperCase()))
      return 'El VIN/NIV requiere de 8 a 32 letras, numeros o guiones.';
    const compra = this.fechaCompra();
    if (!/^\d{4}-\d{2}-\d{2}$/.test(compra) ||
      !Number.isFinite(Date.parse(`${compra}T00:00:00Z`)) ||
      new Date(`${compra}T00:00:00Z`).toISOString().slice(0, 10) !== compra ||
      compra.slice(0, 4) < '1950' || compra > hoyEnAgencia())
      return 'Revisa la fecha de compra (entre 1950 y hoy).';
    if (this.origen() === 'OTRA_AGENCIA' &&
      (!this.agencia().trim() || this.agencia().trim().length > 150))
      return 'Indica el nombre de la otra agencia CFMOTO (maximo 150 caracteres).';
    if (!this.codigoModeloSeleccionado()) return 'Selecciona una familia y un modelo CFMOTO.';
    const modelo = this.modelo();
    if (!modelo || this.modeloId() !== modelo.id)
      return 'El modelo no esta habilitado en el catalogo MySQL.';
    if (modelo.variantes.length > 0 &&
      !modelo.variantes.some(variante => variante.id === this.varianteId()))
      return 'Selecciona una variante activa de MySQL.';
    if (modelo.variantes.length === 0 && this.varianteId() !== null)
      return 'Selecciona una variante valida.';
    const plan = this.plan();
    if (!plan || !this.planTieneEtapasEsperadas(plan.etapas))
      return 'Falta un plan vigente con servicios a 3, 6 y 12 meses.';
    return '';
  }

  private crearSolicitud(): SolicitudRegistro {
    return {
      clienteExistenteId: this.modo() === 'existente' ? this.seleccionado()!.id : null,
      clienteNuevo: this.modo() === 'nuevo' ? {
        nombre: this.nombre().trim(), apellidos: this.apellidos().trim(),
        telefono: this.telefono().trim(), correo: this.correo().trim().toLowerCase()
      } : null,
      moto: { vin: this.vin().trim().toUpperCase(), fechaCompra: this.fechaCompra(),
        modeloId: this.modeloId()!, varianteId: this.varianteId(), planId: this.planId()!,
        origen: this.origen(), soloTaller: this.soloTaller(), agenciaOrigen: this.origen() === 'OTRA_AGENCIA' ? this.agencia().trim() : null },
      contrasenaNueva: this.modo() === 'nuevo' && this.crearCuenta() ? this.contrasena() : null
    };
  }

  private limpiarDespuesDeGuardar(): void {
    const confirmacion = this.exito();
    this.limpiar();
    this.exito.set(confirmacion);
  }

  private mensajeError(e: unknown): string {
    if (e instanceof HttpErrorResponse) {
      if (e.status === 0) return 'No hay conexion con la API. Inicia el backend.';
      if (e.status === 401) return 'La sesion expiro. Inicia sesion nuevamente.';
      if (e.status === 403) return 'Tu cuenta no tiene permisos para este registro.';
      return typeof e.error?.mensaje === 'string' ? e.error.mensaje : `Error HTTP ${e.status}.`;
    }
    return 'No se pudo completar la operacion.';
  }
}

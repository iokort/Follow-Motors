export interface ClienteEncontrado {
  id: string;
  numeroCliente: number;
  nombre: string;
  correo: string | null;
  telefono: string | null;
  totalMotos: number;
  tieneCuenta: boolean;
}
export interface Variante { id: number; codigo: string; nombre: string; }
export interface Modelo { id: number; codigo: string; nombre: string; variantes: Variante[]; }
export interface Etapa { numeroEtapa: number; mesesDesdeCompra: number; nombre: string; }
export interface Plan { id: number; codigo: string; nombre: string; etapas: Etapa[]; }
export interface CatalogoRegistro { modelos: Modelo[]; planes: Plan[]; }
export interface DatosClienteNuevo {
  nombre: string;
  apellidos: string;
  telefono: string;
  correo: string;
}
export interface DatosMotocicleta {
  vin: string;
  fechaCompra: string;
  modeloId: number;
  varianteId: number | null;
  planId: number;
  origen: 'PRINCIPAL' | 'OTRA_AGENCIA';
  agenciaOrigen: string | null;
  soloTaller?: boolean;
}
export interface SolicitudRegistro {
  clienteExistenteId: string | null;
  clienteNuevo: DatosClienteNuevo | null;
  moto: DatosMotocicleta;
  contrasenaNueva: string | null;
}
export interface RegistroConfirmado {
  clienteId: string;
  numeroCliente: number;
  motocicletaId: string;
  vin: string;
  estadoGarantia: string;
  cuentaCreada: boolean;
}

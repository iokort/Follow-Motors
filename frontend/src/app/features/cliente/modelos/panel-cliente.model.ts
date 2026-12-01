export interface PerfilCliente { numeroCliente: number; nombre: string; }
export interface ServicioCliente {
  numero: number; nombre: string; fechaRecomendada: string;
  estado: 'REALIZADO' | 'ATRASADO' | 'PROXIMO' | 'PROGRAMADO' | 'AGENDADO' | 'PENDIENTE_VALIDACION' | 'REQUIERE_CORRECCION';
  diasRestantes: number; fechaRealizada: string | null; kilometraje: number | null; fechaCita?: string|null; estadoCita?: string|null; estadoPlazo?: string|null;
}
export interface HistorialServicio {
  id: string; nombre: string; fecha: string; kilometraje: number; descripcion?: string | null; entregadaUtc?: string | null;
}
export interface MotoCliente {
  id: string; vin: string; modelo: string; codigoModelo: string;
  variante: string | null; codigoVariante: string | null; fechaCompra: string;
  origen: 'FOLLOW_MOTORS' | 'OTRA_AGENCIA'; agenciaOrigen: string | null;
  estadoGarantia: string; servicios: ServicioCliente[];
  proximoServicio: ServicioCliente | null; historial: HistorialServicio[];
}
export interface PanelCliente { perfil: PerfilCliente | null; motos: MotoCliente[]; }

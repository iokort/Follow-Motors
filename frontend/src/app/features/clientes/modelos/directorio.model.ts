import type { MotoCliente } from '../../cliente/modelos/panel-cliente.model';
export interface UnidadDirectorio { clienteId:string; modeloId:number; varianteId:number|null; fechaCompraEditable:boolean; moto:MotoCliente; }
export interface FichaCliente { id:string; numeroCliente:number; nombre:string; correo:string|null; telefono:string|null; correoAcceso:string|null; cuentaActiva:boolean; motos:UnidadDirectorio[]; }
export interface Tecnico {id:string;nombre:string;}
export interface EditarCliente {nombre:string;telefono:string;correo:string;}
export interface EditarMoto {vin:string;modeloId:number;varianteId:number|null;fechaCompra:string;}
export interface ServicioTaller {tecnicoId:string;fecha:string;kilometraje:number;descripcion:string;}

export interface Actividad {id:string;mecanicoId:string;mecanico:string;fecha:string;tipo:string;modelo:string;estado:string;entregada:boolean;}
export interface ModeloReporte {modelo:string;registradas:number;activas:number;altasPeriodo:number;}
export interface Conteo {nombre:string;total:number;}
export interface Perfil {id:string;nombre:string;rol:string;altasClientes:number;altasMotos:number;citasCreadas:number;aprobaciones:number;devoluciones:number;motosActuales:number;trabajosPeriodo:number;citasPeriodo:number;}
export interface Reporte {actividad:Actividad[];modelos:ModeloReporte[];citas:Conteo[];garantias:Conteo[];perfiles:Perfil[];clientesActivos:number;clientesNuevos:number;}
export type Periodo='semana'|'quincena'|'mes'|'anio';

export interface CompletarTrabajo {fecha:string;kilometraje:number;descripcion:string;evidenciaFoto?:string|null;}
export interface CrearMecanico {nombre:string;correo:string;contrasena:string;}
export interface ValidarTrabajo {aprobar:boolean;observaciones:string|null;fechaEsperada:string;kilometrajeEsperado:number;descripcionEsperada:string;evidenciaHashEsperada?:string|null;}

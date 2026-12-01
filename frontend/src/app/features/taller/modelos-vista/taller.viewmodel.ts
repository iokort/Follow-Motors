import { computed, inject, Injectable, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';
import { mensajeApi } from '../../../core/services/api-http.service';
import { hoyEnAgencia } from '../../../shared/utilidades/fechas';
import { sumarDias,rangoValido } from '../../agenda/utilidades/agenda';
import { normalizar } from '../../clientes/utilidades/directorio';
import type { Cita } from '../../agenda/modelos/agenda.model';
import type { CompletarTrabajo,CrearMecanico } from '../modelos/taller.model';
import { TallerApiService } from '../servicios/taller-api.service';
@Injectable()
export class TallerViewModel {
  private readonly api=inject(TallerApiService);private readonly auth=inject(AutenticacionApiService);private readonly ruta=inject(ActivatedRoute);
  readonly gerente=this.ruta.snapshot.routeConfig?.path==='validaciones';
  get hoy():string{return hoyEnAgencia();} readonly desde=signal(sumarDias(this.hoy,-7));readonly hasta=signal(sumarDias(this.hoy,30));
  readonly citas=signal<Cita[]>([]);readonly cargando=signal(false);readonly guardando=signal(false);readonly error=signal('');readonly exito=signal('');
  readonly seleccion=signal<Cita|null>(null);readonly creando=signal(false);readonly termino=signal('');readonly filtro=signal('');
  readonly puedeCrear=computed(()=>this.gerente&&this.auth.sesion()?.permisos.includes('usuarios.crear'));
  readonly visibles=computed(()=>this.citas().filter(c=>(!this.filtro()||this.estado(c)===this.filtro())&&normalizar([c.cliente,c.modelo,c.vin,c.motivo,c.tipoServicio].join(' ')).includes(normalizar(this.termino()))));
  readonly fotoConsulta=signal<{id:string;foto:string}|null>(null);readonly evidenciaCargando=signal(false);readonly evidenciaError=signal('');readonly entrega=signal<Cita|null>(null);
  datos:CompletarTrabajo={fecha:this.hoy,kilometraje:0,descripcion:'',evidenciaFoto:null};
  cuenta:CrearMecanico={nombre:'',correo:'',contrasena:''}; confirmar='';observaciones='';
  estado(c:Cita):string{return c.estado==='CANCELADA'?'CANCELADA':c.trabajo?.estado??c.estado;}
  etiqueta(c:Cita):string{return ({PENDIENTE:'Pendiente de validación',RECHAZADO:'Devuelto para corregir',APROBADO:'Aprobado',CONFIRMADA:'Confirmada',PROGRAMADA:'Programada',REALIZADA:'Realizada',CANCELADA:'Cancelada'} as Record<string,string>)[this.estado(c)]??this.estado(c);}
  tipo(c:Cita):string{return c.tipoServicio.replaceAll('_',' ').toLowerCase();}
  fechaCita(c:Cita):string{return `${c.inicioLocal.slice(0,10)} · ${c.inicioLocal.slice(11,16)}`;}
  esMio(c:Cita):boolean{return !!c.trabajo&&c.trabajo.mecanicoId.toLowerCase()===this.auth.sesion()?.id.toLowerCase();}
  puedeAbrir(c:Cita):boolean{return !this.gerente&&c.estado==='CONFIRMADA'&&(!c.trabajo||c.trabajo.estado==='RECHAZADO'&&this.esMio(c));}
  puedeCompletar(c:Cita):boolean{return this.puedeAbrir(c)&&c.inicioLocal.slice(0,10)<=this.hoy;}
  puedeEntregar(c:Cita):boolean{return !this.gerente&&c.estado==='REALIZADA'&&c.trabajo?.estado==='APROBADO'&&this.esMio(c)&&!c.trabajo.entregadaUtc;}
  async prepararEntrega(c:Cita):Promise<void>{if(this.puedeEntregar(c))this.entrega.set(c);}
  async confirmarEntrega():Promise<void>{const c=this.entrega();if(!c?.trabajo||!this.puedeEntregar(c))return;await this.operar(()=>this.api.entregar(c.trabajo!.id),'Entrega de motocicleta registrada.');}
  async consultarFoto(c:Cita):Promise<void>{
    if(!c.trabajo?.evidenciaHash||(!this.gerente&&!this.esMio(c))||this.evidenciaCargando())return;
    if(this.fotoConsulta()?.id===c.id){this.fotoConsulta.set(null);return;}
    this.evidenciaCargando.set(true);this.error.set('');this.fotoConsulta.set(null);
    try{const d=await this.api.evidencia(c.trabajo.id,this.gerente);if(!d.foto)throw new Error();this.fotoConsulta.set({id:c.id,foto:d.foto});}catch(e){this.error.set(mensajeApi(e));}finally{this.evidenciaCargando.set(false);}
  }
  async cargarFoto(event:Event):Promise<void>{
    const input=event.target as HTMLInputElement;const archivo=input.files?.[0];if(!archivo)return;
    if(!['image/jpeg','image/png'].includes(archivo.type)||archivo.size>512*1024){this.evidenciaError.set('Elige una foto JPG o PNG de hasta 512 KB.');input.value='';return;}
    const c=this.seleccion();this.evidenciaCargando.set(true);this.evidenciaError.set('');
    try{const foto=await new Promise<string>((ok,no)=>{const lector=new FileReader();lector.onload=()=>ok(String(lector.result));lector.onerror=no;lector.readAsDataURL(archivo);});if(this.seleccion()===c)this.datos.evidenciaFoto=foto;}catch{this.evidenciaError.set('No se pudo leer la foto.');}finally{this.evidenciaCargando.set(false);}
  }
  quitarFoto():void{this.datos.evidenciaFoto=null;this.evidenciaError.set('');}

  async cargar():Promise<void>{
    if(this.cargando()||this.guardando())return;this.error.set('');
    if(!this.gerente&&!rangoValido(this.desde(),this.hasta())){this.error.set('Selecciona un intervalo de hasta 93 días.');return;}
    this.cargando.set(true);try{this.citas.set(this.gerente?await this.api.pendientes():await this.api.agenda(this.desde(),this.hasta()));}catch(e){this.error.set(mensajeApi(e));}finally{this.cargando.set(false);}
  }
  async elegir(c:Cita):Promise<void>{
    this.fotoConsulta.set(null);this.creando.set(false);this.error.set('');this.exito.set('');this.evidenciaError.set('');this.seleccion.set(c);this.observaciones='';
    this.datos={fecha:c.trabajo?.fecha??(c.inicioLocal.slice(0,10)>this.hoy?c.inicioLocal.slice(0,10):this.hoy),kilometraje:c.trabajo?.kilometraje??0,descripcion:c.trabajo?.descripcion??'',evidenciaFoto:null};
    if(!c.trabajo?.evidenciaHash)return;
    this.evidenciaCargando.set(true);try{const evidencia=await this.api.evidencia(c.trabajo.id,this.gerente);if(this.seleccion()===c){if(!evidencia.foto)throw new Error();this.datos.evidenciaFoto=evidencia.foto;}}catch{this.evidenciaError.set('No se pudo cargar la evidencia. Cierra y vuelve a abrir el trabajo.');}finally{this.evidenciaCargando.set(false);}
  }
  abrirCuenta():void{this.seleccion.set(null);this.error.set('');this.exito.set('');this.cuenta={nombre:'',correo:'',contrasena:''};this.confirmar='';this.creando.set(true);}
  cerrar():void{if(this.guardando()||this.evidenciaCargando())return;this.entrega.set(null);this.evidenciaError.set('');this.seleccion.set(null);this.creando.set(false);this.cuenta.contrasena='';this.confirmar='';this.error.set('');}
  async completar():Promise<void>{const c=this.seleccion();if(!c||!this.puedeCompletar(c)||this.evidenciaCargando()||this.evidenciaError())return;await this.operar(()=>this.api.completar(c.id,this.datos),'Trabajo enviado al gerente.');}
  async validar(aprobar:boolean):Promise<void>{const c=this.seleccion();if(!this.gerente||!c?.trabajo||c.trabajo.estado!=='PENDIENTE'||this.evidenciaCargando()||this.evidenciaError())return;if((!aprobar||c.trabajo.diasAtraso>0)&&!this.observaciones.trim()){this.error.set('Indica el motivo de devolución o la justificación de tolerancia.');return;}await this.operar(()=>this.api.validar(c.trabajo!.id,{aprobar,observaciones:this.observaciones.trim()||null,fechaEsperada:c.trabajo!.fecha,kilometrajeEsperado:c.trabajo!.kilometraje,descripcionEsperada:c.trabajo!.descripcion,evidenciaHashEsperada:c.trabajo!.evidenciaHash??null}),aprobar?'Trabajo aprobado. Cita y seguimiento actualizados.':'Trabajo devuelto al técnico.');}
  async crear():Promise<void>{if(!this.puedeCrear())return;if(this.cuenta.contrasena!==this.confirmar){this.error.set('Las contraseñas no coinciden.');return;}await this.operar(()=>this.api.crearMecanico(this.cuenta),'Cuenta de mecánico creada. Puede iniciar sesión.');}
  private async operar(accion:()=>Promise<string>,mensaje:string):Promise<void>{if(this.guardando())return;this.guardando.set(true);this.error.set('');this.exito.set('');try{await accion();this.entrega.set(null);this.seleccion.set(null);this.creando.set(false);this.cuenta.contrasena='';this.confirmar='';this.exito.set(mensaje);}catch(e){this.error.set(mensajeApi(e));return;}finally{this.guardando.set(false);}await this.cargar();}
}

import { computed, inject, Injectable, signal } from '@angular/core';
import { mensajeApi } from '../../../core/services/api-http.service';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';
import { DirectorioApiService } from '../servicios/directorio-api.service';
import { RegistroApiService } from '../../registro/servicios/registro-api.service';
import { CatalogoRegistro } from '../../registro/modelos/registro.model';
import { fotoUnidad } from '../../../shared/datos/catalogo-visual';
import { hoyEnAgencia } from '../../../shared/utilidades/fechas';
import { EditarCliente, EditarMoto, FichaCliente, ServicioTaller, Tecnico, UnidadDirectorio } from '../modelos/directorio.model';
import { etiquetaServicio,fechaHoraCita } from "../../cliente/utilidades/seguimiento";
import { ordenarEtapa,servicioEtapa,coincideCliente, coincideUnidad, etiquetaGarantia, mensajeServicio, numeroFM, whatsappUrl } from '../utilidades/directorio';
type Editor = {tipo:'cliente'|'moto'|'taller'|'whatsapp'|'cuenta';cliente:FichaCliente;unidad?:UnidadDirectorio};
@Injectable()
export class DirectorioViewModel {
  private readonly api=inject(DirectorioApiService); private readonly registro=inject(RegistroApiService); private readonly auth=inject(AutenticacionApiService);
  readonly clientes=signal<FichaCliente[]>([]); readonly catalogo=signal<CatalogoRegistro>({modelos:[],planes:[]}); readonly tecnicos=signal<Tecnico[]>([]);
  readonly termino=signal(''); readonly filtroGarantia=signal(''); readonly filtroEtapa=signal(0);
  cambiarPestana(p:'unidades'|'cuentas'):void{this.pestana.set(p);this.filtroEtapa.set(0);this.filtroServicio.set('');}
  cambiarEtapa(n:number):void{this.filtroEtapa.set(n);this.filtroServicio.set('');if(n&&!this.filtroGarantia())this.filtroGarantia.set('VIGENTE');}
  readonly servicioEtapa=servicioEtapa;readonly etiquetaServicio=etiquetaServicio;readonly fechaHoraCita=fechaHoraCita; readonly filtroServicio=signal(''); readonly filtroCuenta=signal(''); readonly pestana=signal<'unidades'|'cuentas'>('unidades');
  readonly cargando=signal(false); readonly guardando=signal(false); readonly error=signal(''); readonly exito=signal(''); readonly editor=signal<Editor|null>(null);
  readonly hoy=hoyEnAgencia(); readonly numeroFM=numeroFM; readonly garantia=etiquetaGarantia;
  readonly puedeEditarMoto=computed(()=>this.auth.sesion()?.permisos.includes('motocicletas.registrar')??false);
  readonly puedeCrearCuenta=computed(()=>this.auth.sesion()?.permisos.includes('usuarios.crear')??false);
  readonly puedeTaller=computed(()=>['trabajos.registrar','trabajos.validar'].every(p=>this.auth.sesion()?.permisos.includes(p)));
  readonly unidades=computed(()=>this.clientes().flatMap(c=>c.motos));
  readonly totalVigentes=computed(()=>this.unidades().filter(u=>u.moto.estadoGarantia==='VIGENTE').length);
  readonly totalSinGarantia=computed(()=>this.unidades().filter(u=>['SIN_REGISTRO','FINALIZADA','INVALIDADA','NO_RECONOCIDA'].includes(u.moto.estadoGarantia)).length);
  readonly totalAtrasados=computed(()=>this.unidades().filter(u=>u.moto.estadoGarantia==='VIGENTE'&&(u.moto.proximoServicio?.estadoPlazo??u.moto.proximoServicio?.estado)==='ATRASADO').length);
  readonly visibles=computed(()=>{
    const etapa=this.pestana()==='unidades'?this.filtroEtapa():0;
    const candidatos=this.clientes().filter(c=>coincideCliente(c,this.termino())&&(!this.filtroCuenta()||(this.filtroCuenta()==='ACTIVA'?c.cuentaActiva:this.filtroCuenta()==='SIN_CUENTA'?!c.correoAcceso:!!c.correoAcceso&&!c.cuentaActiva)));
    if(etapa)return ordenarEtapa(candidatos.map(c=>({...c,motos:c.motos.filter(u=>!this.filtroGarantia()||u.moto.estadoGarantia===this.filtroGarantia())})),etapa,this.filtroServicio());
    return candidatos.filter(c=>!this.filtroGarantia()&&!this.filtroServicio()||c.motos.some(u=>coincideUnidad(u,this.filtroGarantia(),this.filtroServicio())));
  });
  datosCliente:EditarCliente={nombre:'',telefono:'',correo:''};
  datosMoto:EditarMoto={vin:'',modeloId:0,varianteId:null,fechaCompra:''};
  datosTaller:ServicioTaller={tecnicoId:'',fecha:this.hoy,kilometraje:0,descripcion:''};
  correoAcceso=''; clave=''; confirmar=''; mensaje='';
  get variantes(){return this.catalogo().modelos.find(m=>m.id===this.datosMoto.modeloId)?.variantes??[];}
  get enlaceWhatsapp(){return whatsappUrl(this.editor()?.cliente.telefono??null,this.mensaje);}
  async cargar(silencioso=false):Promise<void>{
    if(this.cargando())return; this.cargando.set(true);this.error.set('');
    try {this.clientes.set(await this.api.listar());}catch(e){if(!silencioso)this.clientes.set([]);this.error.set(mensajeApi(e));}finally{this.cargando.set(false);}
  }
  mostrarUnidades(c:FichaCliente):UnidadDirectorio[]{return this.filtroEtapa()&&this.pestana()==='unidades'?c.motos:c.motos.filter(u=>coincideUnidad(u,this.filtroGarantia(),this.filtroServicio()));}
  foto(u: UnidadDirectorio): string { return fotoUnidad(u.moto); }
  editarCliente(c:FichaCliente):void {this.datosCliente={nombre:c.nombre,telefono:c.telefono??'',correo:c.correo??''};this.abrir({tipo:'cliente',cliente:c});}
  async editarMoto(c:FichaCliente,u:UnidadDirectorio):Promise<void>{
    this.datosMoto={vin:u.moto.vin,modeloId:u.modeloId,varianteId:u.varianteId,fechaCompra:u.moto.fechaCompra};this.abrir({tipo:'moto',cliente:c,unidad:u});
    this.catalogo.set({modelos:[],planes:[]}); if(!u.fechaCompraEditable)return;
    this.guardando.set(true);try{this.catalogo.set(await this.registro.obtenerCatalogo());}catch(e){this.error.set(mensajeApi(e));}finally{this.guardando.set(false);}
  }
  cambiarModelo(id:number):void {if(id!==this.datosMoto.modeloId){this.datosMoto.modeloId=id;this.datosMoto.varianteId=null;}}
  async taller(c:FichaCliente,u:UnidadDirectorio):Promise<void>{
    this.datosTaller={tecnicoId:'',fecha:this.hoy,kilometraje:0,descripcion:''};this.abrir({tipo:'taller',cliente:c,unidad:u});this.tecnicos.set([]);
    this.guardando.set(true);try{this.tecnicos.set(await this.api.tecnicos());}catch(e){this.error.set(mensajeApi(e));}finally{this.guardando.set(false);}
  }
  whatsapp(c:FichaCliente,u:UnidadDirectorio):void{this.mensaje=mensajeServicio(c,u);this.abrir({tipo:'whatsapp',cliente:c,unidad:u});}
  cuenta(c:FichaCliente):void {this.correoAcceso=c.correo??'';this.clave='';this.confirmar='';this.abrir({tipo:'cuenta',cliente:c});}
  private abrir(e:Editor):void{this.error.set('');this.exito.set('');this.editor.set(e);}
  cerrar():void{if(this.guardando())return;this.editor.set(null);this.clave='';this.confirmar='';this.error.set('');}
  async guardar():Promise<void>{
    const e=this.editor(); if(!e||e.tipo==='whatsapp'||this.guardando())return;
    this.guardando.set(true);this.error.set('');this.exito.set('');
    try{
      switch(e.tipo){
        case 'cliente': await this.api.editarCliente(e.cliente.id,this.datosCliente);break;
        case 'moto': await this.api.editarMoto(e.cliente.id,e.unidad!.moto.id,this.datosMoto);break;
        case 'taller': await this.api.servicio(e.cliente.id,e.unidad!.moto.id,this.datosTaller);break;
        case 'cuenta': if(this.clave!==this.confirmar||this.clave.length<12){this.error.set('Comprueba ambas contraseñas (mínimo 12 caracteres).');return;} await this.registro.activarCuenta(e.cliente.id,this.correoAcceso,this.clave);break;
      }
      this.editor.set(null);this.clave='';this.confirmar='';this.exito.set('Cambios guardados correctamente.');await this.cargar();
    }catch(err){this.error.set(mensajeApi(err));}finally{this.guardando.set(false);}
  }
}

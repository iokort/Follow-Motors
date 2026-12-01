import { computed, inject, Injectable, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';
import { mensajeApi } from '../../../core/services/api-http.service';
import { numeroFM, normalizar, whatsappUrl, sugerirUnidades } from '../../clientes/utilidades/directorio';
import { hoyEnAgencia } from '../../../shared/utilidades/fechas';
import { CambiarCita,Cita,NuevaCita,UnidadAgenda,TipoServicio } from '../modelos/agenda.model';
import { AgendaApiService } from '../servicios/agenda-api.service';
import { agruparCitas,citaAbierta,fechaLocal,horarioLocal,rangoValido,sumarDias,calendarioMes,intervaloMes,desplazarMes } from '../utilidades/agenda';
@Injectable()
export class AgendaViewModel {
  private readonly api=inject(AgendaApiService);private readonly ruta=inject(ActivatedRoute);private readonly auth=inject(AutenticacionApiService);
  readonly hoy=hoyEnAgencia();readonly fechaLocal=fechaLocal;readonly horarioLocal=horarioLocal;readonly citaAbierta=citaAbierta;
  puedeCambiarCita(c:Cita):boolean{return citaAbierta(c)&&!c.trabajo;}
  readonly mes=signal(this.hoy.slice(0,7));
  readonly desde=signal(intervaloMes(this.mes()).desde);readonly hasta=signal(intervaloMes(this.mes()).hasta);
  readonly citasMes=signal<Cita[]>([]);readonly cargandoMes=signal(false);readonly errorMes=signal('');
  readonly calendario=computed(()=>calendarioMes(this.mes(),this.citasMes()));
  readonly diaSeleccionado=computed(()=>this.desde()===this.hasta()?this.desde():null);
  private solicitudLista=0;private solicitudMes=0;
  readonly numeroFM=numeroFM;
  readonly tiposServicio:ReadonlyArray<{codigo:TipoServicio;nombre:string;puntos:number}>=[
    {codigo:'PRIMER_SERVICIO',nombre:'Primer servicio',puntos:1},{codigo:'SEGUNDO_SERVICIO',nombre:'Segundo servicio',puntos:2},{codigo:'TERCER_SERVICIO',nombre:'Tercer servicio',puntos:3},
    {codigo:'MANTENIMIENTO',nombre:'Mantenimiento general',puntos:1},{codigo:'REPARACION',nombre:'Reparación',puntos:1},{codigo:'CONSULTA',nombre:'Consulta / revisión',puntos:1},{codigo:'GENERAL',nombre:'Otro / sin clasificar',puntos:1}
  ];
  readonly sugerenciasAbiertas=signal(false);readonly indiceSugerencia=signal(-1);
  readonly filtro=signal('');readonly terminoAgenda=signal('');readonly terminoMoto=signal('');
  readonly citas=signal<Cita[]>([]);readonly unidades=signal<UnidadAgenda[]>([]);readonly cargando=signal(false);readonly guardando=signal(false);readonly error=signal('');readonly errorFormulario=signal('');readonly exito=signal('');readonly reprogramando=signal<Cita|null>(null);readonly tipo=signal<'CFMOTO'|'EXTERNA'>('CFMOTO');
  readonly seleccion=signal('');
  readonly puedeCrear=computed(()=>this.auth.sesion()?.permisos.includes('agenda.crear')??false);
  readonly puedeModificar=computed(()=>this.auth.sesion()?.permisos.includes('agenda.modificar')??false);
  readonly opcionesMoto=computed(()=>sugerirUnidades(this.unidades(),this.terminoMoto()));
  readonly mostrarSugerencias=computed(()=>this.sugerenciasAbiertas()&&!this.seleccion()&&!!this.terminoMoto().trim());
  readonly motoSeleccionada=computed(()=>this.unidades().find(x=>x.id===this.seleccion()));
  readonly grupos=computed(()=>agruparCitas(this.citas().filter(c=>(!this.filtro()||c.estado===this.filtro())&&normalizar([c.cliente,c.marca,c.modelo,c.vin,c.motivo].join(' ')).includes(normalizar(this.terminoAgenda())))));
  readonly pendientes=computed(()=>this.citas().filter(c=>c.estado==='PROGRAMADA').length);readonly confirmadas=computed(()=>this.citas().filter(c=>c.estado==='CONFIRMADA').length);readonly citasHoy=computed(()=>this.citas().filter(c=>citaAbierta(c)&&fechaLocal(c.inicioLocal)===this.hoy).length);readonly realizadas=computed(()=>this.citas().filter(c=>c.estado==='REALIZADA').length);
  fecha=sumarDias(this.hoy,1);hora='09:00';duracion=60;motivo='';tipoServicio:TipoServicio='GENERAL';marca='';modelo='';contacto='';telefono='';
  async iniciar():Promise<void>{
    await this.actualizar();if(!this.puedeCrear())return;
    const id=this.ruta.snapshot.queryParamMap.get('moto');if(id&&this.unidades().some(x=>x.id===id))this.seleccionar(id);
  }
  async cargar():Promise<void>{
    const solicitud=++this.solicitudLista;this.error.set('');
    if(!rangoValido(this.desde(),this.hasta())){this.citas.set([]);this.cargando.set(false);this.error.set('Selecciona un intervalo de hasta 93 días.');return;}
    this.cargando.set(true);this.citas.set([]);
    try{const datos=await this.api.listar(this.desde(),this.hasta());if(solicitud===this.solicitudLista)this.citas.set(datos);}
    catch(e){if(solicitud===this.solicitudLista)this.error.set(mensajeApi(e));}
    finally{if(solicitud===this.solicitudLista)this.cargando.set(false);}
  }
  async cargarCalendario():Promise<void>{
    const solicitud=++this.solicitudMes;const rango=intervaloMes(this.mes());this.cargandoMes.set(true);this.errorMes.set('');this.citasMes.set([]);
    try{const datos=await this.api.listar(rango.desde,rango.hasta);if(solicitud===this.solicitudMes)this.citasMes.set(datos);}
    catch(e){if(solicitud===this.solicitudMes)this.errorMes.set(mensajeApi(e));}
    finally{if(solicitud===this.solicitudMes)this.cargandoMes.set(false);}
  }
  private async cargarUnidades():Promise<void>{if(!this.puedeCrear())return;try{this.unidades.set(await this.api.unidades());}catch(e){this.errorFormulario.set(mensajeApi(e));}}
  async actualizar():Promise<void>{await Promise.all([this.cargar(),this.cargarCalendario(),this.cargarUnidades()]);}
  async cambiarMes(mes:string):Promise<void>{
    if(!/^(19[5-9]\d|20\d\d|2100)-(0[1-9]|1[0-2])$/.test(mes)||this.guardando())return;
    this.mes.set(mes);await this.verMesCompleto();
  }
  moverMes(paso:number):void{void this.cambiarMes(desplazarMes(this.mes(),paso));}
  async verMesCompleto():Promise<void>{
    const r=intervaloMes(this.mes());this.desde.set(r.desde);this.hasta.set(r.hasta);await this.actualizar();
  }
  async elegirDia(fecha:string):Promise<void>{
    if(this.guardando())return;
    this.desde.set(fecha);this.hasta.set(fecha);if(fecha>=this.hoy)this.fecha=fecha;await this.cargar();
  }
  nombreServicio(tipo:TipoServicio):string{return this.tiposServicio.find(t=>t.codigo===tipo)?.nombre??'Otro / sin clasificar';}
  puntosServicio(tipo:TipoServicio):number{return this.tiposServicio.find(t=>t.codigo===tipo)?.puntos??1;}
  cambiarTipo(tipo:'CFMOTO'|'EXTERNA'):void{this.tipo.set(tipo);this.limpiarMoto();this.errorFormulario.set('');}
  buscarMoto(termino:string):void{this.tipoServicio='GENERAL';this.seleccion.set('');this.terminoMoto.set(termino);this.sugerenciasAbiertas.set(true);this.indiceSugerencia.set(-1);}
  seleccionar(id:string):void{
    const moto=this.unidades().find(u=>u.id===id);if(!moto)return;
    this.seleccion.set(id);this.terminoMoto.set(`${moto.cliente} · ${moto.modelo}`);this.tipoServicio=moto.etapaAgendada?'GENERAL':this.tipoEtapa(moto.proximaEtapa);this.cerrarSugerencias();
  }
  tipoEtapa(n:number|null|undefined):TipoServicio{return n===1?'PRIMER_SERVICIO':n===2?'SEGUNDO_SERVICIO':n===3?'TERCER_SERVICIO':'GENERAL';}
  tiposDisponibles(){const c=this.reprogramando();const u=c?this.unidades().find(m=>m.id===c.motocicletaId):this.motoSeleccionada();const etapa=u&&(!u.etapaAgendada||c?.tipoServicio===this.tipoEtapa(u.proximaEtapa))?this.tipoEtapa(u.proximaEtapa):'GENERAL';return this.tiposServicio.filter(t=>!['PRIMER_SERVICIO','SEGUNDO_SERVICIO','TERCER_SERVICIO'].includes(t.codigo)||t.codigo===etapa||t.codigo===c?.tipoServicio);}
  limpiarMoto():void{this.tipoServicio='GENERAL';this.seleccion.set('');this.terminoMoto.set('');this.cerrarSugerencias();}
  cerrarSugerencias():void{this.sugerenciasAbiertas.set(false);this.indiceSugerencia.set(-1);}
  cerrarSiSale(evento:FocusEvent):void{if(!(evento.currentTarget as HTMLElement).contains(evento.relatedTarget as Node|null))this.cerrarSugerencias();}
  tecladoMoto(evento:KeyboardEvent):void{
    const opciones=this.opcionesMoto();
    if(evento.key==='Escape'){this.cerrarSugerencias();return;}
    if(this.seleccion())return;
    if(evento.key==='Enter'){evento.preventDefault();if(!opciones.length)return;}
    if(evento.key==='ArrowDown'||evento.key==='ArrowUp'){
      evento.preventDefault();this.sugerenciasAbiertas.set(true);
      const i=this.indiceSugerencia(),n=opciones.length;
      this.indiceSugerencia.set(evento.key==='ArrowDown'?(i+1)%n:i<=0?n-1:i-1);
    }else if(evento.key==='Enter'&&this.mostrarSugerencias()){
      evento.preventDefault();const elegida=opciones[Math.max(0,this.indiceSugerencia())];if(elegida)this.seleccionar(elegida.id);
    }
  }
  reprogramar(c:Cita):void{if(this.guardando())return;this.reprogramando.set(c);this.fecha=fechaLocal(c.inicioLocal);this.hora=horarioLocal(c.inicioLocal);this.duracion=c.duracionMinutos;this.motivo=c.motivo;this.tipoServicio=c.tipoServicio;this.errorFormulario.set('');this.exito.set('');}
  limpiar():void{if(this.guardando())return;this.reiniciar();}
  private reiniciar():void{this.reprogramando.set(null);this.tipo.set('CFMOTO');this.limpiarMoto();const dia=this.diaSeleccionado();this.fecha=dia&&dia>=this.hoy?dia:sumarDias(this.hoy,1);this.hora='09:00';this.duracion=60;this.motivo='';this.tipoServicio='GENERAL';this.marca='';this.modelo='';this.contacto='';this.telefono='';this.errorFormulario.set('');}
  async guardar():Promise<void>{
    if(this.guardando())return;this.errorFormulario.set('');this.exito.set('');
    const inicio=`${this.fecha}T${this.hora}:00`;const c=this.reprogramando();
    if(!this.fecha||!this.hora||!Number.isInteger(this.duracion)||this.duracion<15||this.duracion>480||!this.motivo.trim()){this.errorFormulario.set('Completa la fecha, hora, duración y motivo.');return;}
    if(!c&&this.tipo()==='CFMOTO'&&!this.motoSeleccionada()){this.errorFormulario.set('Selecciona una motocicleta registrada.');return;}
    this.guardando.set(true);try{
      if(c){await this.api.cambiar(c.id,this.cambio(c,'REPROGRAMAR',inicio,this.duracion,this.motivo,this.tipoServicio));}
      else{const ext=this.tipo()==='EXTERNA';const datos:NuevaCita={motocicletaId:ext?null:this.seleccion(),marcaExterna:ext?this.marca:null,modeloExterno:ext?this.modelo:null,contactoExterno:ext?this.contacto:null,telefonoExterno:ext?this.telefono:null,inicioLocal:inicio,duracionMinutos:this.duracion,motivo:this.motivo,tipoServicio:this.tipoServicio};await this.api.crear(datos);}
      this.mes.set(this.fecha.slice(0,7));this.desde.set(this.fecha);this.hasta.set(this.fecha);this.reiniciar();this.exito.set(c?'Cita reprogramada; requiere nueva confirmación.':'Cita programada correctamente.');await this.actualizar();
    }catch(e){this.errorFormulario.set(mensajeApi(e));}finally{this.guardando.set(false);}
  }
  private cambio(c:Cita,accion:CambiarCita['accion'],inicio:string|null=null,duracion:number|null=null,motivo:string|null=null,tipoServicio:TipoServicio|null=null):CambiarCita{return {accion,estadoEsperado:c.estado,inicioEsperado:c.inicioLocal,inicioLocal:inicio,duracionMinutos:duracion,motivo,tipoServicio};}
  async cambiarEstado(c:Cita,accion:'CONFIRMAR'|'CANCELAR'):Promise<void>{
    if(this.guardando()||this.reprogramando())return;if(accion==='CANCELAR'&&!window.confirm(`¿Cancelar la cita de ${c.cliente}? El historial se conserva.`))return;
    this.guardando.set(true);this.error.set('');this.exito.set('');try{await this.api.cambiar(c.id,this.cambio(c,accion));this.exito.set(accion==='CONFIRMAR'?'Cita confirmada.':'Cita cancelada.');await this.actualizar();}catch(e){this.error.set(mensajeApi(e));}finally{this.guardando.set(false);}
  }
  whatsapp(c:Cita):string{
    const base=`Hola, ${c.cliente}. Follow Motors te informa sobre tu cita para ${c.marca} ${c.modelo}: ${fechaLocal(c.inicioLocal)} a las ${horarioLocal(c.inicioLocal)}.`;
    const mensaje=c.estado!=='CANCELADA'&&c.trabajo?.estado==='PENDIENTE'?'Tu trabajo está pendiente de validación por gerencia.':c.estado!=='CANCELADA'&&c.trabajo?.estado==='RECHAZADO'?'Tu trabajo está en revisión del taller.':c.estado==='CANCELADA'?'La cita fue cancelada. Podemos ayudarte a reagendar.':c.estado==='REALIZADA'?'Gracias por visitarnos.':c.estado==='CONFIRMADA'?'Tu cita está confirmada. Te esperamos.':'¿Nos confirmas tu disponibilidad?';
    return whatsappUrl(c.telefono,`${base} ${mensaje}`);
  }
}

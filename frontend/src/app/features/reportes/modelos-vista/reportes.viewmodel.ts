import {computed, inject, Injectable, signal} from '@angular/core';
import {ActivatedRoute} from '@angular/router';
import {mensajeApi} from '../../../core/services/api-http.service';
import {hoyEnAgencia} from '../../../shared/utilidades/fechas';
import type {Periodo,Reporte} from '../modelos/reporte.model';
import {contarTrabajos,deTecnico,intervalo,porTipo,tiposServicio,serieActividad} from '../utilidades/periodos';
import {ReportesApiService} from '../servicios/reportes-api.service';
@Injectable()
export class ReportesViewModel{
  private readonly api=inject(ReportesApiService);private readonly ruta=inject(ActivatedRoute);
  readonly mios=this.ruta.snapshot.routeConfig?.path==='mis-estadisticas';readonly director=this.ruta.snapshot.routeConfig?.path==='director';
  readonly periodo=signal<Periodo>('semana');readonly fecha=signal(hoyEnAgencia());readonly rango=computed(()=>intervalo(this.fecha(),this.periodo()));
  readonly consultado=signal({desde:'',hasta:''});readonly datos=signal<Reporte|null>(null);readonly cargando=signal(false);readonly error=signal('');
  readonly tecnico=signal('');readonly rol=signal('MECANICO');readonly busqueda=signal('');readonly limite=signal(30);
  readonly actividad=computed(()=>deTecnico(this.datos()?.actividad??[],this.tecnico()));
  readonly resumen=computed(()=>contarTrabajos(this.actividad()));readonly tipos=computed(()=>porTipo(this.actividad()));
  readonly tecnicos=computed(()=>{const r=this.datos();if(!r)return [];const perfiles=r.perfiles.filter(p=>p.rol==='MECANICO').map(p=>({id:p.id,nombre:p.nombre}));for(const a of r.actividad)if(!perfiles.some(p=>p.id===a.mecanicoId))perfiles.push({id:a.mecanicoId,nombre:a.mecanico});return perfiles.sort((a,b)=>a.nombre.localeCompare(b.nombre,'es'));});
  readonly perfiles=computed(()=>(this.datos()?.perfiles??[]).filter(p=>p.rol===this.rol()&&p.nombre.toLocaleLowerCase('es').includes(this.busqueda().toLocaleLowerCase('es'))));
  readonly motos=computed(()=>(this.datos()?.modelos??[]).reduce((s,m)=>s+m.registradas,0));
  readonly altas=computed(()=>(this.datos()?.modelos??[]).reduce((s,m)=>s+m.altasPeriodo,0));
  readonly citas=computed(()=>(this.datos()?.citas??[]).reduce((s,c)=>s+c.total,0));
  readonly serie=computed(()=>serieActividad(this.actividad(),this.consultado().desde,this.consultado().hasta));
  readonly maxSerie=computed(()=>Math.max(1,...this.serie().map(t=>t.total)));
  readonly maxTipo=computed(()=>Math.max(1,...this.tipos().map(t=>t.total)));
  nombreTipo(tipo:string){return tiposServicio.find(t=>t[0]===tipo)?.[1]??tipo;}
  etiqueta(estado:string){return estado.replaceAll('_',' ').toLowerCase();}
  resumenTecnico(id:string){return contarTrabajos(deTecnico(this.datos()?.actividad??[],id));}
  verMas():void{this.limite.update(n=>n+30);}
  elegirTecnico(id:string){this.tecnico.set(id);this.limite.set(30);}
  async cargar():Promise<void>{if(this.cargando())return;const r=this.rango();if(!r.desde||!r.hasta){this.error.set('Selecciona una fecha válida.');return;}
    this.cargando.set(true);this.error.set('');this.datos.set(null);this.limite.set(30);try{this.datos.set(await this.api.obtener(this.mios,r.desde,r.hasta));this.consultado.set(r);}catch(e){this.error.set(mensajeApi(e));}finally{this.cargando.set(false);}}
}

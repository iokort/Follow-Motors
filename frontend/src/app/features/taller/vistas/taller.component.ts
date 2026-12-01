import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TallerViewModel } from '../modelos-vista/taller.viewmodel';
@Component({selector:'app-taller',standalone:true,imports:[FormsModule],providers:[TallerViewModel],templateUrl:'./taller.component.html',styleUrls:['../../postventa/postventa.css','./taller.component.css']})
export class TallerComponent implements OnInit,OnDestroy {
  readonly vm=inject(TallerViewModel);private intervalo?:ReturnType<typeof setInterval>;
  ngOnInit():void{void this.vm.cargar();this.intervalo=setInterval(()=>{if(!this.vm.seleccion()&&!this.vm.creando()&&!this.vm.entrega())void this.vm.cargar();},30000);}
  ngOnDestroy():void{clearInterval(this.intervalo);}
}

import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DirectorioViewModel } from '../modelos-vista/directorio.viewmodel';
@Component({selector:'app-directorio',standalone:true,imports:[FormsModule,RouterLink],providers:[DirectorioViewModel],templateUrl:'./directorio.component.html',styleUrls:['../../postventa/postventa.css','./directorio.component.css']})
export class DirectorioComponent implements OnInit, OnDestroy {readonly vm=inject(DirectorioViewModel);private intervalo?: ReturnType<typeof setInterval>;
  ngOnInit():void{void this.vm.cargar();this.intervalo=setInterval(()=>{if(!this.vm.editor()&&!this.vm.guardando())void this.vm.cargar(true);},30000);}
  ngOnDestroy():void{clearInterval(this.intervalo);}
}

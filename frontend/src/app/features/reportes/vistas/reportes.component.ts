import {Component, inject, OnInit} from '@angular/core';
import {FormsModule} from '@angular/forms';
import {ReportesViewModel} from '../modelos-vista/reportes.viewmodel';
@Component({selector:'app-reportes',standalone:true,imports:[FormsModule],providers:[ReportesViewModel],templateUrl:'./reportes.component.html',styleUrls:['../../postventa/postventa.css','./reportes.component.css']})
export class ReportesComponent implements OnInit{
  readonly vm=inject(ReportesViewModel);
  ngOnInit():void{void this.vm.cargar();}
}

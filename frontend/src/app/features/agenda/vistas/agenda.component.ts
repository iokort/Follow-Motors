import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AgendaViewModel } from '../modelos-vista/agenda.viewmodel';
@Component({selector:'app-agenda',standalone:true,imports:[FormsModule,RouterLink],providers:[AgendaViewModel],templateUrl:'./agenda.component.html',styleUrls:['../../postventa/postventa.css','./agenda.component.css']})
export class AgendaComponent implements OnInit {readonly vm=inject(AgendaViewModel);ngOnInit():void{void this.vm.iniciar();}}

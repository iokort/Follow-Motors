import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PanelClienteViewModel } from '../modelos-vista/panel-cliente.viewmodel';

@Component({
  selector: 'app-panel-cliente', standalone: true, imports: [RouterLink],
  providers: [PanelClienteViewModel],
  templateUrl: './panel-cliente.component.html', styleUrl: './panel-cliente.component.css'
})
export class PanelClienteComponent implements OnInit, OnDestroy {
  readonly vm = inject(PanelClienteViewModel);
  private intervalo?: ReturnType<typeof setInterval>;
  ngOnInit():void{void this.vm.cargar();this.intervalo=setInterval(()=>{if(!this.vm.saliendo())void this.vm.cargar(true);},30000);}
  ngOnDestroy():void{clearInterval(this.intervalo);}
}

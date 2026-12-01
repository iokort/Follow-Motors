import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { RegistroViewModel } from '../modelos-vista/registro.viewmodel';

@Component({
  selector: 'app-registro-cliente-moto',
  standalone: true,
  imports: [RouterLink, FormsModule],
  providers: [RegistroViewModel],
  templateUrl: './registro.component.html',
  styleUrl: './registro.component.css'
})
export class RegistroComponent implements OnInit {
  readonly vm = inject(RegistroViewModel);
  ngOnInit(): void { void this.vm.iniciar(); }
}

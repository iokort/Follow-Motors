import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AutenticacionApiService } from '../../../core/services/autenticacion-api.service';

@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './inicio.component.html',
  styleUrl: './inicio.component.css'
})
export class InicioComponent {
  readonly sesion = inject(AutenticacionApiService).sesion;
}

import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { IonButton } from '@ionic/angular/standalone';
import { EstructuraViewModel } from './estructura.viewmodel';

@Component({
  selector: 'app-estructura',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, IonButton],
  providers: [EstructuraViewModel],
  templateUrl: './estructura.component.html',
  styleUrl: './estructura.component.css'
})
export class EstructuraComponent {
  readonly vm = inject(EstructuraViewModel);
}

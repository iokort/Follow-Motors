import { Component, inject } from '@angular/core';
import { IonSpinner } from '@ionic/angular/standalone';
import { LoginViewModel } from './login.viewmodel';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [IonSpinner],
  providers: [LoginViewModel],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  readonly vm = inject(LoginViewModel);
}

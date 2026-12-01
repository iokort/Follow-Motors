import { Component } from '@angular/core';
import { IonApp } from '@ionic/angular/standalone';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, IonApp],
  template: '<ion-app class="follow-motors-app"><router-outlet /></ion-app>'
})
export class AppComponent {}

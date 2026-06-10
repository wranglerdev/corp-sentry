import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BarraUsuarioComponent } from './componentes/barra-usuario.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, BarraUsuarioComponent],
  template: `
    <vigia-barra-usuario />
    <main><router-outlet /></main>
  `,
  styles: [`
    :host { display:block; min-height:100vh; background:#f1f5f9; }
    main { max-width:1280px; margin:0 auto; }
  `],
})
export class AppComponent {
  readonly titulo = 'Vigia';
}

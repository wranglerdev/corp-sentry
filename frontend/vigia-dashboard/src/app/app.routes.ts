import { Routes } from '@angular/router';
import { PainelEventosComponent } from './componentes/painel-eventos.component';

export const routes: Routes = [
  { path: '', component: PainelEventosComponent, title: 'Vigia — Eventos' },
  { path: '**', redirectTo: '' },
];

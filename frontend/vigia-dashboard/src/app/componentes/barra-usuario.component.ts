import { Component, OnInit, inject, signal } from '@angular/core';
import { EventosService } from '../servicos/eventos.service';

@Component({
  selector: 'vigia-barra-usuario',
  standalone: true,
  template: `
    <header class="barra">
      <div class="marca">
        <span class="olho">&#128065;</span>
        <strong>Vigia</strong>
        <span class="sub">Observabilidade de erros</span>
      </div>
      <div class="usuario" title="Usuário autenticado">
        <span class="rotulo">Conectado como</span>
        <span class="nome">{{ usuario() ?? 'anônimo' }}</span>
      </div>
    </header>
  `,
  styles: [`
    .barra { display:flex; justify-content:space-between; align-items:center;
      padding:.7rem 1.2rem; background:#0f172a; color:#e2e8f0; }
    .marca { display:flex; align-items:baseline; gap:.5rem; }
    .marca strong { font-size:1.15rem; }
    .marca .sub { color:#94a3b8; font-size:.8rem; }
    .olho { font-size:1.1rem; }
    .usuario { display:flex; flex-direction:column; align-items:flex-end; }
    .usuario .rotulo { color:#94a3b8; font-size:.7rem; text-transform:uppercase; letter-spacing:.05em; }
    .usuario .nome { font-weight:600; }
  `],
})
export class BarraUsuarioComponent implements OnInit {
  private readonly servico = inject(EventosService);
  readonly usuario = signal<string | null>(null);

  ngOnInit(): void {
    this.servico.usuarioAtual().subscribe({
      next: (r) => this.usuario.set(r.usuario),
      error: () => this.usuario.set(null),
    });
  }
}

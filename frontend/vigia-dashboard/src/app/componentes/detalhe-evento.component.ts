import { DatePipe, KeyValuePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { EventoDetalhe } from '../modelos/evento';

@Component({
  selector: 'vigia-detalhe-evento',
  standalone: true,
  imports: [DatePipe, KeyValuePipe],
  template: `
    <aside class="painel">
      <div class="topo">
        <h2>Evento #{{ evento().id }}</h2>
        <button class="fechar" (click)="fechar.emit()" aria-label="Fechar">&times;</button>
      </div>

      <div class="cabecalho">
        <span class="etiqueta nivel-{{ evento().nivel }}">{{ evento().nivel }}</span>
        <span class="sistema">{{ evento().sistema }}</span>
        <span class="host">{{ evento().host }}</span>
        @if (evento().ambiente) { <span class="ambiente">{{ evento().ambiente }}</span> }
      </div>

      <p class="mensagem">{{ evento().mensagem }}</p>

      <dl class="meta">
        <dt>Ocorrido em</dt><dd>{{ evento().ocorridoEm | date:'dd/MM/yyyy HH:mm:ss' }}</dd>
        <dt>Recebido em</dt><dd>{{ evento().recebidoEm | date:'dd/MM/yyyy HH:mm:ss' }}</dd>
        @if (evento().usuarioApp) { <dt>Usuário (app)</dt><dd>{{ evento().usuarioApp }}</dd> }
        @if (evento().url) { <dt>URL</dt><dd class="quebra">{{ evento().url }}</dd> }
        @if (evento().excecaoTipo) { <dt>Exceção</dt><dd>{{ evento().excecaoTipo }}</dd> }
      </dl>

      @if (evento().trilha.length) {
        <h3>Linha do tempo (o que o usuário fez)</h3>
        <ol class="trilha">
          @for (passo of evento().trilha; track $index) {
            <li>
              <span class="hora">{{ passo.em | date:'HH:mm:ss' }}</span>
              <span class="tipo tipo-{{ passo.tipo }}">{{ passo.tipo }}</span>
              <span class="texto">{{ passo.mensagem }}@if (passo.detalhe) { <em> — {{ passo.detalhe }}</em> }</span>
            </li>
          }
        </ol>
      } @else {
        <p class="vazio">Sem trilha de ações registrada para este evento.</p>
      }

      @if (temDadosExtras()) {
        <h3>Dados extras</h3>
        <dl class="meta">
          @for (par of evento().dadosExtras | keyvalue; track par.key) {
            <dt>{{ par.key }}</dt><dd>{{ par.value }}</dd>
          }
        </dl>
      }

      @if (evento().stackTrace) {
        <h3>Stack trace</h3>
        <pre class="stack">{{ evento().stackTrace }}</pre>
      }
    </aside>
  `,
  styles: [`
    .painel { background:#fff; border-left:4px solid #6366f1; border-radius:8px; padding:1rem 1.2rem;
      box-shadow:0 4px 16px rgba(0,0,0,.08); height:100%; overflow:auto; }
    .topo { display:flex; justify-content:space-between; align-items:center; }
    .topo h2 { margin:0; font-size:1.1rem; }
    .fechar { border:0; background:transparent; font-size:1.6rem; cursor:pointer; color:#64748b; }
    .cabecalho { display:flex; gap:.5rem; flex-wrap:wrap; align-items:center; margin:.6rem 0; }
    .etiqueta { padding:.1rem .5rem; border-radius:999px; color:#fff; font-size:.75rem; font-weight:600; }
    .sistema { font-weight:600; } .host,.ambiente { color:#64748b; font-size:.85rem; }
    .nivel-Erro { background:#dc2626; } .nivel-Aviso { background:#d97706; } .nivel-Info { background:#2563eb; }
    .mensagem { font-size:1rem; margin:.4rem 0 1rem; }
    .meta { display:grid; grid-template-columns:auto 1fr; gap:.2rem .8rem; font-size:.85rem; margin:0 0 1rem; }
    .meta dt { color:#64748b; } .meta dd { margin:0; } .quebra { word-break:break-all; }
    h3 { font-size:.95rem; margin:1rem 0 .4rem; border-bottom:1px solid #e2e8f0; padding-bottom:.2rem; }
    .trilha { list-style:none; margin:0; padding:0; border-left:2px solid #e2e8f0; }
    .trilha li { display:flex; gap:.5rem; align-items:baseline; padding:.25rem 0 .25rem .8rem;
      position:relative; font-size:.85rem; }
    .trilha li::before { content:''; position:absolute; left:-5px; top:.6rem; width:8px; height:8px;
      border-radius:50%; background:#6366f1; }
    .hora { color:#94a3b8; font-variant-numeric:tabular-nums; }
    .tipo { font-size:.7rem; text-transform:uppercase; color:#475569; background:#eef2ff; padding:0 .35rem; border-radius:4px; }
    .stack { background:#0f172a; color:#e2e8f0; padding:.8rem; border-radius:6px; overflow:auto;
      font-size:.78rem; white-space:pre-wrap; }
    .vazio { color:#94a3b8; font-style:italic; }
  `],
})
export class DetalheEventoComponent {
  readonly evento = input.required<EventoDetalhe>();
  readonly fechar = output<void>();

  temDadosExtras(): boolean {
    return Object.keys(this.evento().dadosExtras ?? {}).length > 0;
  }
}

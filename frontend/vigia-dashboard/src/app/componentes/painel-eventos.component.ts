import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { EventosService } from '../servicos/eventos.service';
import {
  EventoDetalhe,
  EventoResumo,
  FiltroEventos,
  PaginaResultado,
  ResumoNivel,
} from '../modelos/evento';
import { DetalheEventoComponent } from './detalhe-evento.component';

interface Preset { rotulo: string; dias: number | null; }

@Component({
  selector: 'vigia-painel-eventos',
  standalone: true,
  imports: [FormsModule, DatePipe, DetalheEventoComponent],
  templateUrl: './painel-eventos.component.html',
  styleUrl: './painel-eventos.component.css',
})
export class PainelEventosComponent implements OnInit {
  private readonly servico = inject(EventosService);

  readonly presets: Preset[] = [
    { rotulo: 'Hoje', dias: 0 },
    { rotulo: '24 horas', dias: 1 },
    { rotulo: '7 dias', dias: 7 },
    { rotulo: '30 dias', dias: 30 },
    { rotulo: 'Tudo', dias: null },
  ];

  // --- estado dos filtros ---
  readonly presetAtivo = signal<Preset>(this.presets[2]);
  readonly sistema = signal('');
  readonly host = signal('');
  readonly nivel = signal('');
  readonly busca = signal('');
  readonly pagina = signal(1);

  // --- dados auxiliares e resultado ---
  readonly sistemas = signal<string[]>([]);
  readonly hosts = signal<string[]>([]);
  readonly resultado = signal<PaginaResultado<EventoResumo> | null>(null);
  readonly resumo = signal<ResumoNivel[]>([]);
  readonly carregando = signal(false);
  readonly selecionado = signal<EventoDetalhe | null>(null);

  readonly totalPaginas = computed(() => {
    const r = this.resultado();
    return r ? Math.max(1, Math.ceil(r.total / r.tamanhoPagina)) : 1;
  });

  ngOnInit(): void {
    this.servico.listarSistemas().subscribe((s) => this.sistemas.set(s));
    this.servico.listarHosts().subscribe((h) => this.hosts.set(h));
    this.consultar();
  }

  definirPreset(p: Preset): void {
    this.presetAtivo.set(p);
    this.pagina.set(1);
    this.consultar();
  }

  aplicarFiltros(): void {
    this.pagina.set(1);
    this.consultar();
  }

  limpar(): void {
    this.sistema.set('');
    this.host.set('');
    this.nivel.set('');
    this.busca.set('');
    this.presetAtivo.set(this.presets[2]);
    this.pagina.set(1);
    this.consultar();
  }

  irPagina(delta: number): void {
    const nova = this.pagina() + delta;
    if (nova < 1 || nova > this.totalPaginas()) return;
    this.pagina.set(nova);
    this.consultar();
  }

  abrir(evento: EventoResumo): void {
    this.servico.obter(evento.id).subscribe((d) => this.selecionado.set(d));
  }

  fechar(): void {
    this.selecionado.set(null);
  }

  contagem(nivel: string): number {
    return this.resumo().find((r) => r.nivel === nivel)?.quantidade ?? 0;
  }

  private consultar(): void {
    this.carregando.set(true);
    const filtro = this.montarFiltro();
    this.servico.consultar(filtro).subscribe({
      next: (r) => { this.resultado.set(r); this.carregando.set(false); },
      error: () => { this.resultado.set(null); this.carregando.set(false); },
    });
    this.servico.resumo({ ...filtro, pagina: undefined, tamanhoPagina: undefined })
      .subscribe((r) => this.resumo.set(r));
  }

  private montarFiltro(): FiltroEventos {
    const dias = this.presetAtivo().dias;
    let dataInicio: string | undefined;
    if (dias !== null) {
      const d = new Date();
      if (dias === 0) d.setHours(0, 0, 0, 0);
      else d.setDate(d.getDate() - dias);
      dataInicio = d.toISOString();
    }
    return {
      dataInicio,
      sistema: this.sistema() || undefined,
      host: this.host() || undefined,
      nivel: this.nivel() || undefined,
      busca: this.busca() || undefined,
      pagina: this.pagina(),
      tamanhoPagina: 50,
    };
  }
}

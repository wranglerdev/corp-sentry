import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  EventoDetalhe,
  EventoResumo,
  FiltroEventos,
  PaginaResultado,
  ResumoNivel,
} from '../modelos/evento';

@Injectable({ providedIn: 'root' })
export class EventosService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBase;

  consultar(filtro: FiltroEventos): Observable<PaginaResultado<EventoResumo>> {
    return this.http.get<PaginaResultado<EventoResumo>>(`${this.base}/eventos`, {
      params: this.montarParametros(filtro),
    });
  }

  obter(id: number): Observable<EventoDetalhe> {
    return this.http.get<EventoDetalhe>(`${this.base}/eventos/${id}`);
  }

  listarSistemas(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/sistemas`);
  }

  listarHosts(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/hosts`);
  }

  resumo(filtro: FiltroEventos): Observable<ResumoNivel[]> {
    return this.http.get<ResumoNivel[]>(`${this.base}/resumo`, {
      params: this.montarParametros(filtro),
    });
  }

  usuarioAtual(): Observable<{ usuario: string | null }> {
    return this.http.get<{ usuario: string | null }>(`${this.base}/usuario-atual`);
  }

  private montarParametros(filtro: FiltroEventos): HttpParams {
    let p = new HttpParams();
    for (const [chave, valor] of Object.entries(filtro)) {
      if (valor !== undefined && valor !== null && valor !== '') {
        p = p.set(chave, String(valor));
      }
    }
    return p;
  }
}

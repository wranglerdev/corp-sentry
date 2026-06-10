import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PainelEventosComponent } from './painel-eventos.component';
import { environment } from '../../environments/environment';

describe('PainelEventosComponent', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PainelEventosComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  function responderCargaInicial() {
    http.expectOne(`${environment.apiBase}/sistemas`).flush(['InternetBanking']);
    http.expectOne(`${environment.apiBase}/hosts`).flush(['SRV-01']);
    http.expectOne((r) => r.url === `${environment.apiBase}/eventos`).flush({
      itens: [{ id: 1, sistema: 'InternetBanking', host: 'SRV-01', nivel: 'Erro',
        mensagem: 'Falha ao salvar', ocorridoEm: '2026-06-10T12:00:00Z', recebidoEm: '2026-06-10T12:00:01Z' }],
      total: 1, pagina: 1, tamanhoPagina: 50,
    });
    http.expectOne((r) => r.url === `${environment.apiBase}/resumo`).flush([{ nivel: 'Erro', quantidade: 1 }]);
  }

  it('carrega e renderiza a lista de eventos', () => {
    const fixture = TestBed.createComponent(PainelEventosComponent);
    fixture.detectChanges(); // dispara ngOnInit
    responderCargaInicial();
    fixture.detectChanges();

    const html = fixture.nativeElement as HTMLElement;
    const linhas = html.querySelectorAll('tbody tr');
    expect(linhas.length).toBe(1);
    expect(html.textContent).toContain('Falha ao salvar');
    expect(html.querySelector('.card.erro .num')?.textContent).toContain('1');
  });

  it('mudar de preset refaz a consulta', () => {
    const fixture = TestBed.createComponent(PainelEventosComponent);
    fixture.detectChanges();
    responderCargaInicial();

    fixture.componentInstance.definirPreset(fixture.componentInstance.presets[0]); // "Hoje"

    http.expectOne((r) => r.url === `${environment.apiBase}/eventos`).flush({
      itens: [], total: 0, pagina: 1, tamanhoPagina: 50,
    });
    http.expectOne((r) => r.url === `${environment.apiBase}/resumo`).flush([]);
    expect(fixture.componentInstance.presetAtivo().rotulo).toBe('Hoje');
  });

  afterEach(() => http.verify());
});

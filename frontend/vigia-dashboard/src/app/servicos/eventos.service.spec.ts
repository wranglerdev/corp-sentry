import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { EventosService } from './eventos.service';
import { credenciaisInterceptor } from './credenciais.interceptor';
import { environment } from '../../environments/environment';
import { PaginaResultado, EventoResumo } from '../modelos/evento';

describe('EventosService', () => {
  let servico: EventosService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([credenciaisInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    servico = TestBed.inject(EventosService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('monta a query apenas com filtros preenchidos', () => {
    servico.consultar({ sistema: 'IB', host: '', pagina: 2 }).subscribe();
    const req = http.expectOne((r) => r.url === `${environment.apiBase}/eventos`);
    expect(req.request.params.get('sistema')).toBe('IB');
    expect(req.request.params.has('host')).toBeFalse();
    expect(req.request.params.get('pagina')).toBe('2');
    req.flush({ itens: [], total: 0, pagina: 2, tamanhoPagina: 50 } as PaginaResultado<EventoResumo>);
  });

  it('busca o detalhe por id', () => {
    servico.obter(42).subscribe();
    const req = http.expectOne(`${environment.apiBase}/eventos/42`);
    expect(req.request.method).toBe('GET');
    req.flush({});
  });

  it('envia credenciais (interceptor)', () => {
    servico.usuarioAtual().subscribe();
    const req = http.expectOne(`${environment.apiBase}/usuario-atual`);
    expect(req.request.withCredentials).toBeTrue();
    req.flush({ usuario: 'DEV\\gil' });
  });
});

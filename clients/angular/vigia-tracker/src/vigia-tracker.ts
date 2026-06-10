// Núcleo do tracker Vigia — sem dependência de framework.
// Mantém uma trilha (ring buffer) das últimas ações e envia o erro com essa trilha.

export interface Breadcrumb {
  em: string;
  tipo: string;
  mensagem: string;
  detalhe?: string;
}

export interface VigiaConfig {
  /** URL base da API do Vigia, ex.: 'http://vigia.intra/api' */
  apiBase: string;
  /** Nome do sistema/app que envia os eventos. */
  sistema: string;
  ambiente?: string;
  /** Máximo de ações guardadas na trilha (default 50). */
  maxBreadcrumbs?: number;
  /** Função opcional que retorna o usuário final logado no app. */
  usuario?: () => string | null;
}

export interface EventoEntrada {
  sistema: string;
  host?: string;
  ambiente?: string;
  nivel: 'Erro' | 'Aviso' | 'Info';
  mensagem: string;
  excecaoTipo?: string;
  stackTrace?: string;
  url?: string;
  usuarioApp?: string | null;
  ocorridoEm?: string;
  trilha?: Breadcrumb[];
  dadosExtras?: Record<string, string>;
}

export class VigiaTracker {
  private readonly trilha: Breadcrumb[] = [];
  private readonly max: number;

  constructor(private readonly cfg: VigiaConfig) {
    this.max = cfg.maxBreadcrumbs ?? 50;
  }

  /** Adiciona uma ação à trilha (navegação, clique, rede, console...). */
  registrarBreadcrumb(tipo: string, mensagem: string, detalhe?: string): void {
    this.trilha.push({ em: new Date().toISOString(), tipo, mensagem, detalhe });
    if (this.trilha.length > this.max) this.trilha.shift();
  }

  /** Envia uma exceção como evento de Erro, junto com a trilha atual. */
  capturarErro(erro: unknown, dadosExtras?: Record<string, string>): void {
    const e = erro as Error;
    this.enviar({
      sistema: this.cfg.sistema,
      ambiente: this.cfg.ambiente,
      nivel: 'Erro',
      mensagem: e?.message ?? String(erro),
      excecaoTipo: e?.name,
      stackTrace: e?.stack,
      url: typeof location !== 'undefined' ? location.href : undefined,
      usuarioApp: this.cfg.usuario?.() ?? null,
      trilha: [...this.trilha],
      dadosExtras,
    });
  }

  /** Envia um log avulso (Aviso/Info). */
  registrar(nivel: 'Aviso' | 'Info', mensagem: string, dadosExtras?: Record<string, string>): void {
    this.enviar({
      sistema: this.cfg.sistema,
      ambiente: this.cfg.ambiente,
      nivel,
      mensagem,
      url: typeof location !== 'undefined' ? location.href : undefined,
      usuarioApp: this.cfg.usuario?.() ?? null,
      trilha: [...this.trilha],
      dadosExtras,
    });
  }

  /** Liga a captura automática no navegador: erros globais, cliques e console. */
  instrumentarNavegador(): void {
    if (typeof window === 'undefined') return;

    window.addEventListener('error', (ev) => this.capturarErro(ev.error ?? ev.message));
    window.addEventListener('unhandledrejection', (ev) => this.capturarErro(ev.reason));

    document.addEventListener('click', (ev) => {
      const alvo = ev.target as HTMLElement | null;
      if (alvo) this.registrarBreadcrumb('clique', this.descreverAlvo(alvo));
    }, { capture: true });

    const original = console.error.bind(console);
    console.error = (...args: unknown[]) => {
      this.registrarBreadcrumb('console', args.map(String).join(' '));
      original(...args);
    };
  }

  private descreverAlvo(el: HTMLElement): string {
    if (el.id) return `#${el.id}`;
    const classe = (el.className || '').toString().trim().split(/\s+/)[0];
    const texto = el.textContent?.trim().slice(0, 30);
    return `${el.tagName.toLowerCase()}${classe ? '.' + classe : ''}${texto ? ` "${texto}"` : ''}`;
  }

  private enviar(evento: EventoEntrada): void {
    try {
      const corpo = JSON.stringify({ ...evento, ocorridoEm: evento.ocorridoEm ?? new Date().toISOString() });
      // keepalive garante o envio mesmo durante navegação/unload.
      fetch(`${this.cfg.apiBase}/eventos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: corpo,
        keepalive: true,
      }).catch(() => void 0);
    } catch {
      // Observabilidade nunca derruba o app: falhas de envio são ignoradas.
    }
  }
}

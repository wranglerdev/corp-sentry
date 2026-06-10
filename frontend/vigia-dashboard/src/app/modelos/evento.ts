export type Nivel = 'Erro' | 'Aviso' | 'Info';

export interface Breadcrumb {
  em: string;
  tipo: string;
  mensagem: string;
  detalhe?: string | null;
}

export interface EventoResumo {
  id: number;
  sistema: string;
  host: string;
  ambiente?: string | null;
  nivel: Nivel;
  mensagem: string;
  excecaoTipo?: string | null;
  url?: string | null;
  usuarioApp?: string | null;
  ocorridoEm: string;
  recebidoEm: string;
}

export interface EventoDetalhe extends EventoResumo {
  stackTrace?: string | null;
  sessaoId?: string | null;
  trilha: Breadcrumb[];
  dadosExtras: Record<string, string>;
}

export interface PaginaResultado<T> {
  itens: T[];
  total: number;
  pagina: number;
  tamanhoPagina: number;
}

export interface ResumoNivel {
  nivel: string;
  quantidade: number;
}

export interface FiltroEventos {
  dataInicio?: string;
  dataFim?: string;
  host?: string;
  sistema?: string;
  nivel?: string;
  busca?: string;
  pagina?: number;
  tamanhoPagina?: number;
}

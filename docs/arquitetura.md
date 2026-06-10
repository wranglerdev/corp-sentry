# Arquitetura do Vigia

## Objetivo

Observabilidade de erros e logs para os sistemas internos, com uma "reprodução de sessão"
leve (trilha de ações / breadcrumbs) que responde **o que o usuário fez antes do erro** —
sem depender de gravação de DOM nem sobrecarregar o banco.

## Componentes

```
┌──────────────┐    POST /api/eventos     ┌──────────────────────┐
│ Apps clientes│ ───────────────────────► │      Vigia.Api        │
│ (.NET/Angular│   (ingestão, aberta)     │  ASP.NET Core (NET10) │
│  via SDKs)   │                          │                       │
└──────────────┘                          │  - Endpoints pt-br    │
                                          │  - Auth fake/Negotiate│      Dapper
┌──────────────┐  GET /api/eventos …      │  - Retenção (worker)  │ ──────────────► ┌─────────┐
│  Dashboard   │ ◄──────────────────────► │                       │                 │  MSSQL  │
│  Angular 19  │   (consulta, Win Auth)   └──────────────────────┘                 └─────────┘
└──────────────┘
```

## Camadas do backend

- **Vigia.Core** — domínio puro, sem dependências de infraestrutura: modelos (`Evento`,
  `EventoEntradaDto`, `Breadcrumb`, `FiltroEventos`…), regras (`ValidadorEvento`,
  `FabricaEvento`, `PoliticaRetencao`, `ResolvedorRetencao`, `GeradorScriptSql`) e
  interfaces (`IRepositorioEventos`, `IProvedorIdentidade`).
- **Vigia.Infra** — acesso a dados com **Dapper**: `RepositorioEventosDapper`,
  `ConstrutorFiltroSql` (WHERE parametrizado) e `OpcoesVigia` (config, incl. nomes de tabela).
- **Vigia.Api** — Minimal API: endpoints, autenticação, header de usuário, comando
  `gerar-sql` e o `ServicoRetencao` (BackgroundService).
- **Vigia.Tests** — xUnit (TDD): testes de domínio, do construtor de filtro, de API
  (WebApplicationFactory) e integração opcional contra MSSQL.

## Decisões-chave

| Tema | Decisão | Porquê |
|------|---------|--------|
| Session replay | Trilha de ações (breadcrumbs) em JSON no próprio evento | Leve no banco; sem libs pesadas |
| Acesso a dados | Dapper + script SQL gerado | Mínimo de libs; controle total do SQL e dos **nomes de tabela** |
| Schema | `scripts/criar-tabelas.sql` gerado da config; DBA executa | Bancos corporativos preferem rodar scripts revisados |
| Ingestão | Aberta na intranet | Simplicidade no MVP (evoluível para chave por sistema) |
| Consulta | Protegida por Windows Auth | Saber quem acessa, sem RBAC |
| Identidade | `IProvedorIdentidade` trocável (fake/Negotiate) | Dev em Linux, produção em Windows |
| Retenção | `VIGIA_RETENCAO_DIAS` (default -1 = indeterminado) | Requisito de negócio |

## Modelo de dados

Tabela única (nome configurável, default `VIGIA_EVENTOS`). `Breadcrumbs` e `DadosExtras`
são colunas JSON (`NVARCHAR(MAX)`). Índices em `OcorridoEm`, `Sistema`, `Host`, `Nivel`
para os filtros do dashboard. Detalhes em [`scripts/criar-tabelas.sql`](../scripts/criar-tabelas.sql).

## Fluxos

- **Ingestão**: app cliente → `POST /api/eventos` → `ValidadorEvento` → `FabricaEvento`
  (default de nível/horário, serialização da trilha) → `RepositorioEventosDapper.Inserir`.
- **Consulta**: dashboard → `GET /api/eventos?…` (Windows Auth) → `ConstrutorFiltroSql`
  → paginação `OFFSET/FETCH` → resposta enxuta (`EventoResumoDto`); detalhe traz a trilha.
- **Retenção**: `ServicoRetencao` roda 1x/dia; se dias > 0, apaga eventos anteriores ao corte.

## Configuração

Tudo em `backend/Vigia.Api/appsettings.json` (seção `Vigia`) — ver tabela no
[README](../README.md). Veja também [windows-auth.md](windows-auth.md),
[api-rest.md](api-rest.md), [integracao-dotnet.md](integracao-dotnet.md) e
[integracao-angular.md](integracao-angular.md).

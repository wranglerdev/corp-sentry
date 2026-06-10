# Backlog — Vigia

Fluxo: cada item nasce em **A fazer**, vai para **Em andamento** quando começa, e
para **Concluído** com o hash do commit (TDD: teste primeiro → implementação → refactor).

## Em andamento

_(nada — MVP completo)_

## A fazer

_(vazio — todos os marcos do MVP entregues após o M7)_

## Concluído

- [x] **M7 — Documentação**: `arquitetura.md`, `api-rest.md`, `integracao-dotnet.md`,
  `integracao-angular.md` (17 e 19), `windows-auth.md` (simulação + migração) e índice no README.
- [x] **M6 — SDKs de integração**: `Vigia.Client` (.NET, multi-target net8/net10) com
  `VigiaClient`, `AddVigia` e `ProvedorLogVigia` (captura do `ILogger`); `vigia-tracker`
  (Angular) com núcleo agnóstico (trilha/breadcrumbs + envio) e adaptadores `provideVigia`
  (standalone/19), `provedoresVigia` (NgModule/17), `VigiaErrorHandler` e `vigiaInterceptor`.
- [x] **M5 — Dashboard Angular 19**: shell com `BarraUsuarioComponent` (usuário logado),
  `PainelEventosComponent` (presets de data em chips, selects de sistema/host/nível, busca,
  cards de resumo, lista paginada) e `DetalheEventoComponent` (stacktrace + linha do tempo de
  breadcrumbs + dados extras). `EventosService` + interceptor de credenciais. 8 testes Karma verdes.
- [x] **M4 — Retenção de logs**: `ResolvedorRetencao` (env `VIGIA_RETENCAO_DIAS` sobrepõe config,
  default -1) + `ServicoRetencao` (`BackgroundService` diário). 48 testes.
- [x] **M3 — API REST + auth**: endpoints pt-br (`/api/eventos`, `/eventos/lote`, `/eventos/{id}`,
  `/sistemas`, `/hosts`, `/resumo`, `/usuario-atual`, `/saude`); ingestão aberta e consulta
  protegida; identidade fake (dev) / Negotiate (corporativo); header `X-Usuario-Autenticado`;
  CORS; comando `gerar-sql`. Testes WebApplicationFactory + integração real no MSSQL (Podman). 46 testes.
- [x] **M2 — Infra (Dapper + SQL)**: `OpcoesVigia`/`TabelasVigia` (nomes configuráveis),
  `ConstrutorFiltroSql` (WHERE parametrizado, testado sem banco), `RepositorioEventosDapper`
  (CRUD/consulta/distintos/resumo/retenção/`GarantirEsquema`). Teste de integração opcional
  via `VIGIA_TEST_CONN`. 38 testes verdes.
- [x] **M1 — Core (domínio + TDD)**: modelos (`Evento`, `EventoEntradaDto`, `Breadcrumb`,
  `FiltroEventos`, `PaginaResultado`, `ResumoNivel`, `Niveis`), regras (`ValidadorEvento`,
  `FabricaEvento`, `PoliticaRetencao`, `GeradorScriptSql`) e interfaces
  (`IRepositorioEventos`, `IProvedorIdentidade`). 33 testes xUnit verdes.
- [x] **M0 — Scaffold**: `git init`, estrutura de pastas, solução .NET 10 (`backend/Vigia.slnx`
  com Core/Infra/Api/Tests), SDK .NET (`clients/dotnet/Vigia.Client`), app Angular 19
  (`frontend/vigia-dashboard`), `BACKLOG.md`, `README.md`, `.gitignore`.

## Ideias / evolução futura (fora do MVP)

- Replay de DOM completo (rrweb) como opção avançada ao breadcrumbs.
- Chave de API por sistema na ingestão (hoje aberta na intranet).
- Alertas (e-mail/Teams) por volume de erros.
- Agrupamento de erros por "fingerprint" (deduplicação).

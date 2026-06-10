# Vigia

Sistema interno de **observabilidade de erros e logs** (estilo Sentry) para ambiente
corporativo, com um "session replay" leve baseado em **trilha de ações (breadcrumbs)** —
para descobrir *o que o usuário fez antes do erro* sem pesar no banco.

> **Vigia** = "aquele que observa/guarda". Rotas, títulos e nomes em **pt-br**.

## Stack

- **Backend:** .NET 10 (ASP.NET Core Minimal API) + Dapper + MSSQL Server
- **Frontend:** Angular 19 (standalone + signals)
- **Auth:** Windows Authentication (Negotiate) no corporativo; identidade simulada no Linux (dev)

## Estrutura

```
backend/      Vigia.Core (domínio) · Vigia.Infra (Dapper/SQL) · Vigia.Api · Vigia.Tests
frontend/     vigia-dashboard (Angular 19)
clients/      dotnet/Vigia.Client (SDK .NET) · angular/vigia-tracker (SDK Angular)
docs/         arquitetura, API REST, integrações, windows-auth
scripts/      criar-tabelas.sql (gerado a partir do appsettings)
BACKLOG.md    o que foi feito / está sendo feito / a fazer
```

## Como rodar (dev)

### 1. Banco (MSSQL via Podman)

```bash
podman run -d --name vigia-mssql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Vigia!Dev123" \
  -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Gerar o script de tabelas (nomes vêm do appsettings) e aplicar

```bash
# Crie o database uma vez (o script gerado cria apenas a TABELA):
#   CREATE DATABASE Vigia;
dotnet run --project backend/Vigia.Api -- gerar-sql   # gera scripts/criar-tabelas.sql
# aplique scripts/criar-tabelas.sql no banco (DBA / sqlcmd / Azure Data Studio)
```

> Em dev, com `Vigia:CriarTabelasNoStartup: true`, a API cria a **tabela** automaticamente
> ao subir (desde que o **database** já exista). Se o banco não existir, a API sobe mesmo
> assim e apenas registra um aviso.

> Para **renomear as tabelas** antes de criar: edite `Vigia:Tabelas` no
> `backend/Vigia.Api/appsettings.json`, regenere o script e aplique.

### 3. API (você roda)

```bash
dotnet run --project backend/Vigia.Api
```

### 4. Dashboard (você roda)

```bash
cd frontend/vigia-dashboard && npm install && ng serve
```

### Testes

```bash
dotnet test backend/Vigia.slnx
cd frontend/vigia-dashboard && ng test --watch=false --browsers=ChromeHeadless
```

> Para rodar o teste de integração real do banco: defina `VIGIA_TEST_CONN` apontando para
> um MSSQL (ex.: o container Podman) antes do `dotnet test`. Sem a variável, ele é ignorado.

## Documentação

- [`docs/arquitetura.md`](docs/arquitetura.md) — visão geral e decisões
- [`docs/api-rest.md`](docs/api-rest.md) — endpoints REST (pt-br)
- [`docs/integracao-dotnet.md`](docs/integracao-dotnet.md) — trackear apps .NET
- [`docs/integracao-angular.md`](docs/integracao-angular.md) — trackear apps Angular 17 e 19
- [`docs/windows-auth.md`](docs/windows-auth.md) — simulação no Linux e migração ao corporativo

## Configuração principal (`backend/Vigia.Api/appsettings.json`)

| Chave | Default | Descrição |
|------|---------|-----------|
| `Vigia:Tabelas:Eventos` | `VIGIA_EVENTOS` | Nome da tabela (editável antes do create) |
| `Vigia:RetencaoDias` | `-1` | Dias para manter logs; `-1` = indeterminado |
| `Vigia:UsuarioFake` | `DEV\gil` | Usuário simulado em dev (Linux) |
| `ConnectionStrings:Vigia` | — | Conexão MSSQL |

> A retenção também pode ser definida pela variável de ambiente `VIGIA_RETENCAO_DIAS`.

Veja `docs/` para integração de apps .NET/Angular e a documentação REST.

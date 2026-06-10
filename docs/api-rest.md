# API REST do Vigia

Base: `http://<host>:5110/api` (dev). Todas as rotas e nomes em **pt-br**.
Corpo em JSON (camelCase). Datas em ISO 8601 (UTC).

## Autenticação

- **Ingestão** (`POST /api/eventos`, `/eventos/lote`) e `GET /api/saude`: **abertas** (intranet).
- **Consulta** (`GET /api/eventos`, `/eventos/{id}`, `/sistemas`, `/hosts`, `/resumo`,
  `/usuario-atual`): exigem **Windows Authentication** (Negotiate) no corporativo. Em dev,
  uma identidade simulada é injetada automaticamente (ver [windows-auth.md](windows-auth.md)).
- Toda resposta autenticada inclui o header **`X-Usuario-Autenticado: DOMINIO\usuario`**.

---

## Ingestão

### `POST /api/eventos`
Registra um evento. Campos obrigatórios: `sistema`, `host`, `mensagem`.

```http
POST /api/eventos
Content-Type: application/json

{
  "sistema": "InternetBanking",
  "host": "SRV-APP-01",
  "ambiente": "Producao",
  "nivel": "Erro",
  "mensagem": "NullReferenceException ao salvar cliente",
  "excecaoTipo": "System.NullReferenceException",
  "stackTrace": "  at ...",
  "url": "/clientes/123",
  "usuarioApp": "joao.silva",
  "ocorridoEm": "2026-06-10T14:02:05Z",
  "trilha": [
    { "em": "2026-06-10T14:02:01Z", "tipo": "navegacao", "mensagem": "/clientes" },
    { "em": "2026-06-10T14:02:05Z", "tipo": "clique", "mensagem": "#btn-salvar" }
  ],
  "dadosExtras": { "versaoApp": "3.4.1" }
}
```

| Campo | Tipo | Obrigatório | Observação |
|-------|------|:----------:|-----------|
| `sistema` | string | ✔ | Nome do sistema de origem |
| `host` | string | ✔ | Servidor/máquina de origem |
| `mensagem` | string | ✔ | Mensagem do erro/log |
| `nivel` | string | — | `Erro` (default) \| `Aviso` \| `Info` |
| `ambiente` | string | — | Ex.: Producao/Homologacao |
| `excecaoTipo`, `stackTrace`, `url`, `usuarioApp`, `sessaoId` | string | — | |
| `ocorridoEm` | datetime | — | Default: horário de recepção |
| `trilha` | Breadcrumb[] | — | Linha do tempo de ações |
| `dadosExtras` | objeto string→string | — | Tags livres |

**Respostas:** `201 Created` `{ "id": 123 }` · `400 Bad Request` `{ "erros": ["..."] }`.

### `POST /api/eventos/lote`
Mesmo formato, recebendo um **array**. Se algum item for inválido, retorna `400` com
`{ "erros": [ { "indice": 0, "erros": ["..."] } ] }`; senão `200 { "recebidos": N }`.

---

## Consulta (Windows Auth)

### `GET /api/eventos`
Lista paginada (mais recentes primeiro). Query params:

| Param | Tipo | Default | Descrição |
|-------|------|---------|-----------|
| `dataInicio` / `dataFim` | datetime | — | Intervalo por `ocorridoEm` |
| `host` / `sistema` / `nivel` | string | — | Filtro exato |
| `busca` | string | — | LIKE em `mensagem`/`excecaoTipo` |
| `pagina` | int | 1 | |
| `tamanhoPagina` | int | 50 | Máx. 200 |

```json
{
  "itens": [
    { "id": 123, "sistema": "InternetBanking", "host": "SRV-APP-01",
      "nivel": "Erro", "mensagem": "NullReference…", "ocorridoEm": "2026-06-10T14:02:05Z",
      "recebidoEm": "2026-06-10T14:02:06Z" }
  ],
  "total": 348, "pagina": 1, "tamanhoPagina": 50
}
```

### `GET /api/eventos/{id}`
Detalhe completo com `stackTrace`, `trilha` (desserializada) e `dadosExtras`.
`404` se não existir.

### `GET /api/sistemas` · `GET /api/hosts`
Listas de valores distintos (alimentam os filtros do dashboard). Retornam `string[]`.

### `GET /api/resumo`
Contagem por nível (aceita os mesmos filtros). Retorna `[{ "nivel": "Erro", "quantidade": 42 }]`.

### `GET /api/usuario-atual`
`{ "usuario": "DOMINIO\\joao.silva" }` — quem está autenticado.

### `GET /api/saude`
`{ "status": "ok", "em": "..." }` — aberto, para health-check.

---

## Exemplos rápidos (curl)

```bash
# Enviar um erro
curl -X POST http://localhost:5110/api/eventos -H "Content-Type: application/json" \
  -d '{"sistema":"IB","host":"SRV-01","mensagem":"teste","nivel":"Erro"}'

# Consultar (em dev a identidade é simulada; no corporativo use --negotiate -u :)
curl "http://localhost:5110/api/eventos?sistema=IB&nivel=Erro" -i
```

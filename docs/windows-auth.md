# Windows Authentication — simulação (Linux/dev) e produção (corporativo)

O Vigia identifica **quem está logado** nas rotas de consulta. No ambiente corporativo isso
vem do **Windows Authentication (Negotiate/Kerberos/NTLM)**. Como o desenvolvimento é em
**Linux**, onde o Windows Auth do navegador não se aplica, usamos uma **identidade simulada**
em `Development`. Este documento mostra como a simulação funciona e **exatamente o que mudar**
para ir ao corporativo.

## Como está hoje (dev em Linux)

A seleção é por ambiente, em `backend/Vigia.Api/Program.cs`:

```csharp
// Registro de serviços
if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
}
builder.Services.AddAuthorization();

// Pipeline
if (app.Environment.IsDevelopment())
    app.UseMiddleware<AutenticacaoFakeMiddleware>(); // SIMULAÇÃO — remover no corporativo
else
    app.UseAuthentication();

app.UseMiddleware<HeaderUsuarioMiddleware>();
app.UseAuthorization();
```

- Em **Development**, o `AutenticacaoFakeMiddleware`
  (`backend/Vigia.Api/Autenticacao/AutenticacaoFakeMiddleware.cs`) injeta um usuário fixo,
  lido de `Vigia:UsuarioFake` (`appsettings.json`, default `DEV\gil`), como identidade
  autenticada. Assim, todo o restante do pipeline (autorização, header, `IProvedorIdentidade`)
  funciona **igual ao corporativo**.
- Em qualquer outro ambiente, entra o **Negotiate** real e o `AutenticacaoFakeMiddleware`
  **não é registrado**.

O componente que lê o usuário (`ProvedorIdentidadeHttp`) e o que escreve o header
(`HeaderUsuarioMiddleware`, `X-Usuario-Autenticado`) **não mudam** entre os ambientes — eles
só leem `HttpContext.User.Identity.Name`.

Para testar outro usuário em dev, altere `Vigia:UsuarioFake` no `appsettings.Development.json`.

---

## Indo para o corporativo (Windows)

Como a troca já é automática por ambiente, **basta publicar com ambiente diferente de
Development** (ex.: `ASPNETCORE_ENVIRONMENT=Production`). Ainda assim, recomendamos os passos
abaixo para deixar a simulação **fora** do binário de produção.

### Passo 1 — Hospedagem com Windows Auth habilitado

- **IIS / IIS Express:** habilite *Windows Authentication* e desabilite *Anonymous* no site;
  no `web.config` gerado, `forwardWindowsAuthToken="true"`.
- **HTTP.sys / Kestrel:** configure o Negotiate conforme a doc oficial
  (`AddNegotiate` já está no projeto). Em domínio, Kerberos funciona inclusive em Linux.

### Passo 2 — (Opcional, recomendado) remover a simulação do código

No `Program.cs`, troque o bloco do pipeline por **apenas**:

```csharp
app.UseAuthentication();
app.UseMiddleware<HeaderUsuarioMiddleware>();
app.UseAuthorization();
```

E, se quiser, simplifique o registro removendo o `if`:

```csharp
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
builder.Services.AddAuthorization();
```

Depois, **apague** o arquivo `Autenticacao/AutenticacaoFakeMiddleware.cs` e a opção
`Vigia:UsuarioFake` do `appsettings.json`. Nada mais precisa mudar:
`ProvedorIdentidadeHttp` e `HeaderUsuarioMiddleware` continuam lendo o usuário real.

### Passo 3 — Forçar autenticação em todas as rotas de consulta

Já está feito: o grupo seguro usa `.RequireAuthorization()`
(`backend/Vigia.Api/Endpoints/EndpointsVigia.cs`). Se quiser exigir autenticação no app
inteiro (exceto ingestão/saúde, que são `AllowAnonymous`), adicione a *fallback policy*:

```csharp
builder.Services.AddAuthorization(o => o.FallbackPolicy = o.DefaultPolicy);
```

### Passo 4 — CORS com credenciais

O dashboard envia credenciais (interceptor `credenciaisInterceptor`). Garanta que a origem
do dashboard esteja em `Vigia:OrigensPermitidas` (a política já usa `AllowCredentials()` e
expõe o header `X-Usuario-Autenticado`). **Não** use `AllowAnyOrigin` junto com credenciais.

---

## Checklist de migração

- [ ] Publicar com `ASPNETCORE_ENVIRONMENT` ≠ `Development`.
- [ ] Habilitar Windows Auth na hospedagem (IIS/HTTP.sys) e desabilitar anônimo.
- [ ] (Opcional) Remover `AutenticacaoFakeMiddleware` e `Vigia:UsuarioFake`.
- [ ] Conferir `Vigia:OrigensPermitidas` com a URL real do dashboard.
- [ ] Validar `GET /api/usuario-atual` retornando `DOMINIO\usuario` e o header
      `X-Usuario-Autenticado` presente nas respostas.

> Resumo: a única coisa específica de Linux/dev é o `AutenticacaoFakeMiddleware`, ativado
> só em `Development`. Todo o resto do código de identidade é o mesmo nos dois mundos.

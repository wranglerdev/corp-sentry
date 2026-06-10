# Integração — servidores .NET

Como mandar erros e logs de um app .NET para o Vigia usando o SDK
`clients/dotnet/Vigia.Client` (multi-target **net8.0** e **net10.0**).

## 1. Referenciar o SDK

Adicione uma referência ao projeto (ou empacote como NuGet interno):

```xml
<ProjectReference Include="..\..\clients\dotnet\Vigia.Client\Vigia.Client.csproj" />
```

## 2. Registrar no `Program.cs`

```csharp
using Vigia.Client;

builder.Services.AddVigia(op =>
{
    op.UrlBase  = "http://vigia.intra/api";   // API do Vigia
    op.Sistema  = "InternetBanking";          // nome do seu sistema
    op.Ambiente = builder.Environment.EnvironmentName;
    // op.Host = "SRV-APP-01";                 // opcional; default = Environment.MachineName
});

// (Opcional, recomendado) capturar automaticamente o ILogger a partir de Warning:
builder.Logging.AddVigia();
```

Com `builder.Logging.AddVigia()`, qualquer `_logger.LogError(ex, "...")` /
`LogWarning(...)` do seu código já é enviado ao Vigia (categorias `Microsoft.*` e
`System.*` são ignoradas para evitar ruído). Ajuste `op.NivelMinimoCaptura` se quiser.

## 3. Capturar exceções não tratadas (middleware)

Para registrar qualquer exceção que "vaze" de um request:

```csharp
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Exception ex)
    {
        var vigia = ctx.RequestServices.GetRequiredService<VigiaClient>();
        await vigia.CapturarExcecao(ex, url: ctx.Request.Path,
            usuario: ctx.User.Identity?.Name);
        throw; // re-lança para o tratamento padrão continuar
    }
});
```

## 4. Envio manual

```csharp
public class ClientesController(VigiaClient vigia)
{
    public async Task Salvar()
    {
        try { /* ... */ }
        catch (Exception ex)
        {
            await vigia.CapturarExcecao(ex, url: "/clientes/salvar",
                dadosExtras: new() { ["clienteId"] = "123" });
            throw;
        }
    }
}

// Log avulso:
await vigia.Registrar("Aviso", "Fila de processamento acima de 1000 itens");
```

## Garantias

- O `VigiaClient` **nunca lança** ao reportar (falha de rede é engolida): observabilidade
  não pode derrubar o app.
- Preenche `Host`, `Sistema`, `Ambiente` e `OcorridoEm` automaticamente se não informados.

## Trilha de ações no backend

A trilha (breadcrumbs) faz mais sentido no front (cliques/navegação). No backend, use
`dadosExtras` para anexar contexto (IDs de correlação, parâmetros relevantes). Veja
[integracao-angular.md](integracao-angular.md) para a captura automática no navegador.

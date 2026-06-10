using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.Extensions.Options;
using Vigia.Api.Autenticacao;
using Vigia.Api.Endpoints;
using Vigia.Core.Abstracoes;
using Vigia.Core.Regras;
using Vigia.Infra;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<OpcoesVigia>(builder.Configuration.GetSection(OpcoesVigia.Secao));

// ---- Comando utilitário: gerar o script SQL e sair ----
// Uso: dotnet run --project backend/Vigia.Api -- gerar-sql
if (args.Contains("gerar-sql"))
{
    var opcoes = builder.Configuration.GetSection(OpcoesVigia.Secao).Get<OpcoesVigia>() ?? new OpcoesVigia();
    var script = GeradorScriptSql.Gerar(opcoes.Tabelas.Eventos);
    var destino = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "scripts", "criar-tabelas.sql"));
    Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
    File.WriteAllText(destino, script);
    Console.WriteLine($"Script gerado para a tabela '{opcoes.Tabelas.Eventos}' em: {destino}");
    return;
}

// ---- Serviços ----
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IProvedorIdentidade, ProvedorIdentidadeHttp>();

builder.Services.AddSingleton<IRepositorioEventos>(sp =>
{
    var opcoes = sp.GetRequiredService<IOptions<OpcoesVigia>>().Value;
    var conexao = builder.Configuration.GetConnectionString("Vigia")
        ?? throw new InvalidOperationException("ConnectionStrings:Vigia não configurada.");
    return new RepositorioEventosDapper(conexao, opcoes.Tabelas.Eventos);
});

builder.Services.AddHostedService<Vigia.Api.ServicoRetencao>();

var origens = builder.Configuration.GetSection("Vigia:OrigensPermitidas").Get<string[]>()
              ?? ["http://localhost:4200"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(origens)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
    .WithExposedHeaders(HeaderUsuarioMiddleware.Header)));

// Windows Auth (Negotiate) só fora de Development. Em dev, usa identidade simulada.
if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
}
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
    app.UseMiddleware<AutenticacaoFakeMiddleware>(); // SIMULAÇÃO — remover no corporativo
else
    app.UseAuthentication();

app.UseMiddleware<HeaderUsuarioMiddleware>();
app.UseAuthorization();

app.MapearEndpointsVigia();

// Criação opcional da tabela no startup (cômodo em dev). Não derruba a API se o banco
// ainda não existe — o DBA pode rodar scripts/criar-tabelas.sql depois.
var opcoesApp = app.Services.GetRequiredService<IOptions<OpcoesVigia>>().Value;
if (opcoesApp.CriarTabelasNoStartup)
{
    try { await app.Services.GetRequiredService<IRepositorioEventos>().GarantirEsquema(); }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Não foi possível garantir o esquema no startup. " +
            "Rode scripts/criar-tabelas.sql manualmente.");
    }
}

app.Run();

// Necessário para os testes com WebApplicationFactory.
public partial class Program;

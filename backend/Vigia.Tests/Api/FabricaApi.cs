using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vigia.Core.Abstracoes;

namespace Vigia.Tests.Api;

/// <summary>
/// Sobe a API em memória no ambiente Development (auth simulada ativa) e troca o
/// repositório por um fake — assim os testes de API não dependem de MSSQL.
/// </summary>
public sealed class FabricaApi : WebApplicationFactory<Program>
{
    public RepositorioFake Repo { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(servicos =>
        {
            servicos.AddSingleton<IRepositorioEventos>(Repo);
        });
    }
}

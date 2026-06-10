using Microsoft.Extensions.Options;
using Vigia.Core.Abstracoes;
using Vigia.Core.Regras;
using Vigia.Infra;

namespace Vigia.Api;

/// <summary>
/// Limpa periodicamente os eventos mais antigos que o limite de retenção.
/// Limite vem de VIGIA_RETENCAO_DIAS (env) ou Vigia:RetencaoDias; -1 (default) = nunca limpa.
/// </summary>
public sealed class ServicoRetencao(
    IRepositorioEventos repositorio,
    IOptions<OpcoesVigia> opcoes,
    ILogger<ServicoRetencao> log) : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await ExecutarLimpeza(ct); }
            catch (Exception ex) { log.LogError(ex, "Falha ao aplicar a retenção de logs."); }

            try { await Task.Delay(Intervalo, ct); }
            catch (OperationCanceledException) { break; }
        }
    }

    private async Task ExecutarLimpeza(CancellationToken ct)
    {
        var dias = ResolvedorRetencao.Resolver(
            opcoes.Value.RetencaoDias,
            Environment.GetEnvironmentVariable(ResolvedorRetencao.NomeVariavel));

        if (!PoliticaRetencao.DeveLimpar(dias))
        {
            log.LogInformation("Retenção indeterminada ({dias}); nenhum evento será removido.", dias);
            return;
        }

        var corte = PoliticaRetencao.DataCorte(dias, DateTime.UtcNow);
        var removidos = await repositorio.RemoverAnterioresA(corte, ct);
        log.LogInformation("Retenção de {dias} dias: {n} evento(s) anterior(es) a {corte:u} removido(s).",
            dias, removidos, corte);
    }
}

using Microsoft.Data.Sqlite;
using Vigia.Core.Modelos;
using Vigia.Core.Regras;
using Vigia.Infra;
using Xunit;

namespace Vigia.Tests.Infra;

/// <summary>
/// Testes de integração reais contra SQLite. Só rodam quando a variável de ambiente
/// VIGIA_TEST_CONN está definida (ex.: "Data Source=vigia-teste.db"). Caso contrário, são ignorados.
/// </summary>
public class RepositorioEventosIntegracaoTests
{
    private static string? Conexao => Environment.GetEnvironmentVariable("VIGIA_TEST_CONN");
    private static bool Habilitado => !string.IsNullOrWhiteSpace(Conexao);

    [Fact]
    public async Task Insere_consulta_e_remove_por_retencao()
    {
        // Sem banco configurado, o teste é ignorado (retorno antecipado).
        if (!Habilitado) return;

        var tabela = "VIGIA_TESTE_" + Guid.NewGuid().ToString("N")[..8];
        var repo = new RepositorioEventosDapper(Conexao!, tabela);
        await repo.GarantirEsquema();
        try
        {
            var agora = DateTime.UtcNow;
            var antigo = FabricaEvento.Criar(
                new EventoEntradaDto { Sistema = "IB", Host = "SRV-01", Mensagem = "erro antigo", OcorridoEm = agora.AddDays(-10) }, agora);
            var recente = FabricaEvento.Criar(
                new EventoEntradaDto { Sistema = "IB", Host = "SRV-01", Mensagem = "erro recente" }, agora);

            await repo.Inserir(antigo);
            var idRecente = await repo.Inserir(recente);
            Assert.True(idRecente > 0);

            var pagina = await repo.Consultar(new FiltroEventos { Sistema = "IB" });
            Assert.Equal(2, pagina.Total);

            var detalhe = await repo.ObterPorId(idRecente);
            Assert.NotNull(detalhe);
            Assert.Equal("erro recente", detalhe!.Mensagem);

            Assert.Contains("IB", await repo.ListarSistemas());

            var removidos = await repo.RemoverAnterioresA(PoliticaRetencao.DataCorte(7, agora));
            Assert.Equal(1, removidos);
        }
        finally
        {
            await using var con = new SqliteConnection(Conexao);
            await con.OpenAsync();
            await using var cmd = new SqliteCommand($"DROP TABLE IF EXISTS [{tabela}];", con);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}

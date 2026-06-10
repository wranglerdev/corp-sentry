using Vigia.Core.Regras;
using Xunit;

namespace Vigia.Tests.Core;

public class PoliticaRetencaoTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Nao_limpa_quando_indeterminado_ou_zero(int dias)
    {
        Assert.False(PoliticaRetencao.DeveLimpar(dias));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    [InlineData(365)]
    public void Limpa_quando_positivo(int dias)
    {
        Assert.True(PoliticaRetencao.DeveLimpar(dias));
    }

    [Fact]
    public void Calcula_data_de_corte()
    {
        var agora = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal(agora.AddDays(-30), PoliticaRetencao.DataCorte(30, agora));
    }

    [Fact]
    public void Data_de_corte_lanca_quando_indeterminado()
    {
        var agora = DateTime.UtcNow;
        Assert.Throws<InvalidOperationException>(() => PoliticaRetencao.DataCorte(-1, agora));
    }
}

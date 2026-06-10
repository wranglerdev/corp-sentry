using Vigia.Core.Modelos;
using Vigia.Infra;
using Xunit;

namespace Vigia.Tests.Infra;

public class ConstrutorFiltroSqlTests
{
    [Fact]
    public void Sem_filtros_nao_gera_where()
    {
        var f = ConstrutorFiltroSql.Construir(new FiltroEventos());
        Assert.Equal("", f.Where);
        Assert.Empty(f.Parametros);
    }

    [Fact]
    public void Combina_varios_filtros_com_AND()
    {
        var f = ConstrutorFiltroSql.Construir(new FiltroEventos
        {
            Sistema = "IB",
            Host = "SRV-01",
            Nivel = Niveis.Erro,
        });

        Assert.StartsWith("WHERE ", f.Where);
        Assert.Contains("[Sistema] = @sistema", f.Where);
        Assert.Contains("[Host] = @host", f.Where);
        Assert.Contains("[Nivel] = @nivel", f.Where);
        Assert.Equal(2, System.Text.RegularExpressions.Regex.Matches(f.Where, " AND ").Count);
        Assert.Equal("IB", f.Parametros["sistema"]);
    }

    [Fact]
    public void Busca_vira_like_com_curingas()
    {
        var f = ConstrutorFiltroSql.Construir(new FiltroEventos { Busca = "timeout" });
        Assert.Contains("LIKE @busca", f.Where);
        Assert.Equal("%timeout%", f.Parametros["busca"]);
    }

    [Fact]
    public void Intervalo_de_datas_gera_dois_limites()
    {
        var f = ConstrutorFiltroSql.Construir(new FiltroEventos
        {
            DataInicio = new DateTime(2026, 6, 1),
            DataFim = new DateTime(2026, 6, 10),
        });
        Assert.Contains("[OcorridoEm] >= @dataInicio", f.Where);
        Assert.Contains("[OcorridoEm] <= @dataFim", f.Where);
    }
}

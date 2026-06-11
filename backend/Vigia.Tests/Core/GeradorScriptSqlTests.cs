using Vigia.Core.Regras;
using Xunit;

namespace Vigia.Tests.Core;

public class GeradorScriptSqlTests
{
    [Fact]
    public void Usa_o_nome_de_tabela_informado()
    {
        var sql = GeradorScriptSql.Gerar("MEUS_EVENTOS");
        Assert.Contains("[MEUS_EVENTOS]", sql);
        Assert.Contains("IX_MEUS_EVENTOS_OcorridoEm", sql);
    }

    [Fact]
    public void Script_e_idempotente()
    {
        var sql = GeradorScriptSql.Gerar("VIGIA_EVENTOS");
        Assert.Contains("CREATE TABLE IF NOT EXISTS", sql);
        Assert.Contains("CREATE INDEX IF NOT EXISTS", sql);
    }

    [Theory]
    [InlineData("")]
    [InlineData("tabela; DROP TABLE x")]
    [InlineData("nome com espaco")]
    [InlineData("1comeca_com_numero")]
    public void Rejeita_nome_invalido(string nome)
    {
        Assert.Throws<ArgumentException>(() => GeradorScriptSql.Gerar(nome));
    }

    [Theory]
    [InlineData("VIGIA_EVENTOS")]
    [InlineData("_eventos")]
    [InlineData("Eventos2")]
    public void Aceita_nome_valido(string nome)
    {
        GeradorScriptSql.GarantirNomeValido(nome); // não lança
    }
}

using Vigia.Core.Modelos;
using Vigia.Core.Regras;
using Xunit;

namespace Vigia.Tests.Core;

public class ValidadorEventoTests
{
    private static EventoEntradaDto Valido() => new()
    {
        Sistema = "InternetBanking",
        Host = "SRV-APP-01",
        Mensagem = "NullReferenceException ao salvar cliente",
        Nivel = Niveis.Erro,
    };

    [Fact]
    public void Aceita_payload_completo()
    {
        var resultado = ValidadorEvento.Validar(Valido());
        Assert.True(resultado.Valido);
        Assert.Empty(resultado.Erros);
    }

    [Fact]
    public void Aceita_sem_nivel_pois_e_opcional()
    {
        var dto = Valido();
        dto.Nivel = null;
        Assert.True(ValidadorEvento.Validar(dto).Valido);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejeita_sem_sistema(string? sistema)
    {
        var dto = Valido();
        dto.Sistema = sistema;
        Assert.False(ValidadorEvento.Validar(dto).Valido);
    }

    [Fact]
    public void Rejeita_sem_host_e_sem_mensagem_acumulando_erros()
    {
        var dto = Valido();
        dto.Host = null;
        dto.Mensagem = null;
        var resultado = ValidadorEvento.Validar(dto);
        Assert.False(resultado.Valido);
        Assert.Equal(2, resultado.Erros.Count);
    }

    [Fact]
    public void Rejeita_nivel_invalido()
    {
        var dto = Valido();
        dto.Nivel = "Critico";
        Assert.False(ValidadorEvento.Validar(dto).Valido);
    }
}

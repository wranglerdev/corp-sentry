using System.Text.Json;
using Vigia.Core.Modelos;
using Vigia.Core.Regras;
using Xunit;

namespace Vigia.Tests.Core;

public class FabricaEventoTests
{
    private static readonly DateTime Agora = new(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Usa_horario_de_recepcao_quando_ocorridoEm_nulo()
    {
        var dto = new EventoEntradaDto { Sistema = "S", Host = "H", Mensagem = "M", OcorridoEm = null };
        var evento = FabricaEvento.Criar(dto, Agora);
        Assert.Equal(Agora, evento.OcorridoEm);
        Assert.Equal(Agora, evento.RecebidoEm);
    }

    [Fact]
    public void Preserva_ocorridoEm_do_cliente()
    {
        var ocorrido = Agora.AddMinutes(-5);
        var dto = new EventoEntradaDto { Sistema = "S", Host = "H", Mensagem = "M", OcorridoEm = ocorrido };
        var evento = FabricaEvento.Criar(dto, Agora);
        Assert.Equal(ocorrido, evento.OcorridoEm);
        Assert.Equal(Agora, evento.RecebidoEm);
    }

    [Fact]
    public void Aplica_nivel_padrao_Erro_quando_ausente()
    {
        var dto = new EventoEntradaDto { Sistema = "S", Host = "H", Mensagem = "M", Nivel = null };
        Assert.Equal(Niveis.Erro, FabricaEvento.Criar(dto, Agora).Nivel);
    }

    [Fact]
    public void Serializa_trilha_em_json()
    {
        var dto = new EventoEntradaDto
        {
            Sistema = "S", Host = "H", Mensagem = "M",
            Trilha =
            [
                new Breadcrumb(Agora, "navegacao", "/clientes"),
                new Breadcrumb(Agora, "clique", "#btn-salvar"),
            ],
        };

        var evento = FabricaEvento.Criar(dto, Agora);

        Assert.NotNull(evento.Breadcrumbs);
        var trilha = JsonSerializer.Deserialize<List<Breadcrumb>>(evento.Breadcrumbs!, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(2, trilha!.Count);
        Assert.Equal("navegacao", trilha[0].Tipo);
    }

    [Fact]
    public void Trilha_vazia_vira_null()
    {
        var dto = new EventoEntradaDto { Sistema = "S", Host = "H", Mensagem = "M", Trilha = [] };
        Assert.Null(FabricaEvento.Criar(dto, Agora).Breadcrumbs);
    }

    [Fact]
    public void Faz_trim_dos_campos()
    {
        var dto = new EventoEntradaDto { Sistema = "  S  ", Host = " H ", Mensagem = " M " };
        var evento = FabricaEvento.Criar(dto, Agora);
        Assert.Equal("S", evento.Sistema);
        Assert.Equal("H", evento.Host);
        Assert.Equal("M", evento.Mensagem);
    }
}

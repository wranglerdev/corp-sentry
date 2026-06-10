using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Vigia.Api.Autenticacao;
using Vigia.Core.Modelos;
using Xunit;

namespace Vigia.Tests.Api;

public class EndpointsVigiaTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private readonly FabricaApi _fabrica = fabrica;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task Saude_responde_ok()
    {
        var cliente = _fabrica.CreateClient();
        var resposta = await cliente.GetAsync("/api/saude");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Ingestao_aceita_evento_valido_e_retorna_201()
    {
        var cliente = _fabrica.CreateClient();
        var dto = new EventoEntradaDto
        {
            Sistema = "InternetBanking", Host = "SRV-01", Mensagem = "Erro X",
            Trilha = [new Breadcrumb(DateTime.UtcNow, "clique", "#botao")],
        };

        var resposta = await cliente.PostAsJsonAsync("/api/eventos", dto);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(corpo.GetProperty("id").GetInt64() > 0);
    }

    [Fact]
    public async Task Ingestao_rejeita_evento_invalido_com_400()
    {
        var cliente = _fabrica.CreateClient();
        var resposta = await cliente.PostAsJsonAsync("/api/eventos", new EventoEntradaDto { Sistema = "S" });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Consulta_retorna_evento_inserido_e_header_de_usuario()
    {
        var cliente = _fabrica.CreateClient();
        await cliente.PostAsJsonAsync("/api/eventos", new EventoEntradaDto
        {
            Sistema = "Cartoes", Host = "SRV-09", Mensagem = "timeout no gateway", Nivel = Niveis.Aviso,
        });

        var resposta = await cliente.GetAsync("/api/eventos?sistema=Cartoes");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.True(resposta.Headers.Contains(HeaderUsuarioMiddleware.Header));

        var pagina = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(pagina.GetProperty("total").GetInt64() >= 1);
    }

    [Fact]
    public async Task Detalhe_traz_trilha_desserializada()
    {
        var cliente = _fabrica.CreateClient();
        var criacao = await cliente.PostAsJsonAsync("/api/eventos", new EventoEntradaDto
        {
            Sistema = "Pix", Host = "SRV-02", Mensagem = "falha",
            Trilha = [new Breadcrumb(DateTime.UtcNow, "navegacao", "/pagar")],
        });
        var id = (await criacao.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt64();

        var detalhe = await cliente.GetFromJsonAsync<JsonElement>($"/api/eventos/{id}");
        var trilha = detalhe.GetProperty("trilha");
        Assert.Equal(1, trilha.GetArrayLength());
        Assert.Equal("navegacao", trilha[0].GetProperty("tipo").GetString());
    }

    [Fact]
    public async Task Detalhe_inexistente_retorna_404()
    {
        var cliente = _fabrica.CreateClient();
        var resposta = await cliente.GetAsync("/api/eventos/999999");
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task UsuarioAtual_retorna_o_usuario_simulado()
    {
        var cliente = _fabrica.CreateClient();
        var corpo = await cliente.GetFromJsonAsync<JsonElement>("/api/usuario-atual");
        Assert.False(string.IsNullOrWhiteSpace(corpo.GetProperty("usuario").GetString()));
    }
}

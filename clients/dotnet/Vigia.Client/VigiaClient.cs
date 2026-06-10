using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace Vigia.Client;

/// <summary>Evento enviado para a API do Vigia (espelha o contrato de ingestão).</summary>
public sealed class EventoEntrada
{
    public string? Sistema { get; set; }
    public string? Host { get; set; }
    public string? Ambiente { get; set; }
    public string? Nivel { get; set; }
    public string? Mensagem { get; set; }
    public string? ExcecaoTipo { get; set; }
    public string? StackTrace { get; set; }
    public string? Url { get; set; }
    public string? UsuarioApp { get; set; }
    public DateTime? OcorridoEm { get; set; }
    public Dictionary<string, string>? DadosExtras { get; set; }
}

/// <summary>Envia erros e logs de um app .NET para o Vigia. Nunca lança ao reportar.</summary>
public sealed class VigiaClient(HttpClient http, IOptions<OpcoesVigiaClient> opcoes)
{
    private readonly OpcoesVigiaClient _op = opcoes.Value;

    public Task CapturarExcecao(Exception ex, string? url = null, string? usuario = null,
        Dictionary<string, string>? dadosExtras = null, CancellationToken ct = default) =>
        Enviar(new EventoEntrada
        {
            Nivel = "Erro",
            Mensagem = ex.Message,
            ExcecaoTipo = ex.GetType().FullName,
            StackTrace = ex.ToString(),
            Url = url,
            UsuarioApp = usuario,
            DadosExtras = dadosExtras,
        }, ct);

    public Task Registrar(string nivel, string mensagem, string? url = null,
        Dictionary<string, string>? dadosExtras = null, CancellationToken ct = default) =>
        Enviar(new EventoEntrada { Nivel = nivel, Mensagem = mensagem, Url = url, DadosExtras = dadosExtras }, ct);

    public async Task Enviar(EventoEntrada evento, CancellationToken ct = default)
    {
        evento.Sistema ??= _op.Sistema;
        evento.Host ??= _op.Host ?? Environment.MachineName;
        evento.Ambiente ??= _op.Ambiente;
        evento.OcorridoEm ??= DateTime.UtcNow;

        try
        {
            using var resp = await http.PostAsJsonAsync($"{_op.UrlBase}/eventos", evento, ct);
        }
        catch
        {
            // Observabilidade nunca pode derrubar o app cliente: falha de envio é ignorada.
        }
    }
}

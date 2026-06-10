using System.Text.Json;
using Vigia.Core.Modelos;

namespace Vigia.Api.Contratos;

/// <summary>Resumo de evento para a listagem (payload enxuto, sem stack/breadcrumbs).</summary>
public sealed record EventoResumoDto(
    long Id, string Sistema, string Host, string? Ambiente, string Nivel,
    string Mensagem, string? ExcecaoTipo, string? Url, string? UsuarioApp,
    DateTime OcorridoEm, DateTime RecebidoEm);

/// <summary>Detalhe completo de um evento, com a trilha de ações já desserializada.</summary>
public sealed record EventoDetalheDto(
    long Id, string Sistema, string Host, string? Ambiente, string Nivel,
    string Mensagem, string? ExcecaoTipo, string? StackTrace, string? Url,
    string? UsuarioApp, string? SessaoId, DateTime OcorridoEm, DateTime RecebidoEm,
    IReadOnlyList<Breadcrumb> Trilha, IReadOnlyDictionary<string, string> DadosExtras);

public static class MapeadorEvento
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static EventoResumoDto ParaResumo(Evento e) => new(
        e.Id, e.Sistema, e.Host, e.Ambiente, e.Nivel, e.Mensagem,
        e.ExcecaoTipo, e.Url, e.UsuarioApp, e.OcorridoEm, e.RecebidoEm);

    public static EventoDetalheDto ParaDetalhe(Evento e) => new(
        e.Id, e.Sistema, e.Host, e.Ambiente, e.Nivel, e.Mensagem, e.ExcecaoTipo,
        e.StackTrace, e.Url, e.UsuarioApp, e.SessaoId, e.OcorridoEm, e.RecebidoEm,
        Desserializar<List<Breadcrumb>>(e.Breadcrumbs) ?? [],
        Desserializar<Dictionary<string, string>>(e.DadosExtras) ?? []);

    private static T? Desserializar<T>(string? json) where T : class =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json, Json);
}

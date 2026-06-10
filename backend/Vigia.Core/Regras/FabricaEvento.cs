using System.Text.Json;
using Vigia.Core.Modelos;

namespace Vigia.Core.Regras;

/// <summary>Converte o payload de ingestão em um <see cref="Evento"/> pronto para persistir.</summary>
public static class FabricaEvento
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static Evento Criar(EventoEntradaDto dto, DateTime recebidoEm)
    {
        var nivel = Niveis.EhValido(dto.Nivel) ? dto.Nivel! : Niveis.Erro;

        return new Evento
        {
            Sistema = dto.Sistema!.Trim(),
            Host = dto.Host!.Trim(),
            Ambiente = Vazio(dto.Ambiente),
            Nivel = nivel,
            Mensagem = dto.Mensagem!.Trim(),
            ExcecaoTipo = Vazio(dto.ExcecaoTipo),
            StackTrace = Vazio(dto.StackTrace),
            Url = Vazio(dto.Url),
            UsuarioApp = Vazio(dto.UsuarioApp),
            SessaoId = Vazio(dto.SessaoId),
            Breadcrumbs = dto.Trilha is { Count: > 0 } ? JsonSerializer.Serialize(dto.Trilha, Json) : null,
            DadosExtras = dto.DadosExtras is { Count: > 0 } ? JsonSerializer.Serialize(dto.DadosExtras, Json) : null,
            OcorridoEm = dto.OcorridoEm ?? recebidoEm,
            RecebidoEm = recebidoEm,
        };
    }

    private static string? Vazio(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}

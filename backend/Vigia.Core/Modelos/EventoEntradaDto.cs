namespace Vigia.Core.Modelos;

/// <summary>Payload de ingestão enviado pelos apps clientes (.NET/Angular).</summary>
public sealed class EventoEntradaDto
{
    public string? Sistema { get; set; }
    public string? Host { get; set; }
    public string? Ambiente { get; set; }
    public string? Nivel { get; set; }
    public string? Mensagem { get; set; }
    public string? ExcecaoTipo { get; set; }
    public string? StackTrace { get; set; }
    public string? Url { get; set; }

    /// <summary>Usuário final logado no app cliente, se conhecido.</summary>
    public string? UsuarioApp { get; set; }
    public string? SessaoId { get; set; }

    /// <summary>Momento em que o erro ocorreu no cliente. Se nulo, usa o horário de recepção.</summary>
    public DateTime? OcorridoEm { get; set; }

    /// <summary>Trilha de ações que antecederam o erro.</summary>
    public List<Breadcrumb>? Trilha { get; set; }

    /// <summary>Pares chave/valor livres para contexto adicional (tags).</summary>
    public Dictionary<string, string>? DadosExtras { get; set; }
}

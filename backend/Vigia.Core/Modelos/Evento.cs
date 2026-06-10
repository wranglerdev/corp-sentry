namespace Vigia.Core.Modelos;

/// <summary>Evento persistido. Breadcrumbs e dados extras ficam como JSON (banco leve).</summary>
public sealed class Evento
{
    public long Id { get; set; }
    public string Sistema { get; set; } = "";
    public string Host { get; set; } = "";
    public string? Ambiente { get; set; }
    public string Nivel { get; set; } = Niveis.Erro;
    public string Mensagem { get; set; } = "";
    public string? ExcecaoTipo { get; set; }
    public string? StackTrace { get; set; }
    public string? Url { get; set; }
    public string? UsuarioApp { get; set; }
    public string? SessaoId { get; set; }

    /// <summary>Trilha de ações serializada como JSON (array de <see cref="Breadcrumb"/>).</summary>
    public string? Breadcrumbs { get; set; }

    /// <summary>Dados extras serializados como JSON (objeto chave/valor).</summary>
    public string? DadosExtras { get; set; }

    public DateTime OcorridoEm { get; set; }
    public DateTime RecebidoEm { get; set; }
}

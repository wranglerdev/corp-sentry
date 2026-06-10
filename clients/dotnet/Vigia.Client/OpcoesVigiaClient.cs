using Microsoft.Extensions.Logging;

namespace Vigia.Client;

/// <summary>Configuração do cliente Vigia para apps .NET.</summary>
public sealed class OpcoesVigiaClient
{
    /// <summary>URL base da API do Vigia, ex.: http://vigia.intra/api</summary>
    public string UrlBase { get; set; } = "";

    /// <summary>Nome do sistema que está enviando os eventos (obrigatório).</summary>
    public string Sistema { get; set; } = "";

    /// <summary>Ambiente lógico (Producao, Homologacao, Desenvolvimento...).</summary>
    public string? Ambiente { get; set; }

    /// <summary>Host de origem; se vazio, usa o nome da máquina.</summary>
    public string? Host { get; set; }

    /// <summary>Capturar logs do ILogger a partir deste nível (default: Warning).</summary>
    public LogLevel NivelMinimoCaptura { get; set; } = LogLevel.Warning;
}

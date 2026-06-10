using Vigia.Core.Regras;

namespace Vigia.Infra;

/// <summary>Opções do Vigia, vinculadas à seção "Vigia" do appsettings.</summary>
public sealed class OpcoesVigia
{
    public const string Secao = "Vigia";

    public TabelasVigia Tabelas { get; set; } = new();

    /// <summary>Dias para manter os logs; -1 (default) = tempo indeterminado.</summary>
    public int RetencaoDias { get; set; } = PoliticaRetencao.Indeterminado;

    /// <summary>Usuário simulado em dev (Linux), quando o Windows Auth não está disponível.</summary>
    public string UsuarioFake { get; set; } = @"DEV\gil";

    /// <summary>Se verdadeiro, a API cria a tabela no startup (cômodo em dev). Default false.</summary>
    public bool CriarTabelasNoStartup { get; set; }
}

/// <summary>Nomes de tabela configuráveis — editar antes de gerar/rodar o create.</summary>
public sealed class TabelasVigia
{
    public string Eventos { get; set; } = "VIGIA_EVENTOS";
}

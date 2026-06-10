namespace Vigia.Core.Modelos;

/// <summary>Critérios de consulta da lista de eventos.</summary>
public sealed class FiltroEventos
{
    public const int TamanhoPaginaPadrao = 50;
    public const int TamanhoPaginaMaximo = 200;

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string? Host { get; set; }
    public string? Sistema { get; set; }
    public string? Nivel { get; set; }
    public string? Busca { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = TamanhoPaginaPadrao;

    /// <summary>Garante página >= 1 e tamanho dentro dos limites. Retorna o próprio filtro.</summary>
    public FiltroEventos Normalizar()
    {
        if (Pagina < 1) Pagina = 1;
        if (TamanhoPagina < 1) TamanhoPagina = TamanhoPaginaPadrao;
        if (TamanhoPagina > TamanhoPaginaMaximo) TamanhoPagina = TamanhoPaginaMaximo;
        return this;
    }

    /// <summary>Quantidade de registros a pular conforme a paginação normalizada.</summary>
    public int Deslocamento => (Pagina - 1) * TamanhoPagina;
}

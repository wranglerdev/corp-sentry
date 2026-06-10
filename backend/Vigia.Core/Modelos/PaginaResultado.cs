namespace Vigia.Core.Modelos;

/// <summary>Página de resultados com o total geral (para paginação no dashboard).</summary>
public sealed record PaginaResultado<T>(
    IReadOnlyList<T> Itens,
    long Total,
    int Pagina,
    int TamanhoPagina);

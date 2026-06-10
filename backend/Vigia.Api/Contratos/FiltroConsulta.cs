using Microsoft.AspNetCore.Mvc;
using Vigia.Core.Modelos;

namespace Vigia.Api.Contratos;

/// <summary>Parâmetros de consulta (query string em pt-br) ligados via [AsParameters].</summary>
public sealed class FiltroConsulta
{
    [FromQuery(Name = "dataInicio")] public DateTime? DataInicio { get; set; }
    [FromQuery(Name = "dataFim")] public DateTime? DataFim { get; set; }
    [FromQuery(Name = "host")] public string? Host { get; set; }
    [FromQuery(Name = "sistema")] public string? Sistema { get; set; }
    [FromQuery(Name = "nivel")] public string? Nivel { get; set; }
    [FromQuery(Name = "busca")] public string? Busca { get; set; }
    [FromQuery(Name = "pagina")] public int? Pagina { get; set; }
    [FromQuery(Name = "tamanhoPagina")] public int? TamanhoPagina { get; set; }

    public FiltroEventos ParaFiltro() => new()
    {
        DataInicio = DataInicio,
        DataFim = DataFim,
        Host = Host,
        Sistema = Sistema,
        Nivel = Nivel,
        Busca = Busca,
        Pagina = Pagina ?? 1,
        TamanhoPagina = TamanhoPagina ?? FiltroEventos.TamanhoPaginaPadrao,
    };
}

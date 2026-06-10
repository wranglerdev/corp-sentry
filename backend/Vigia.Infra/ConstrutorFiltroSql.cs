using Vigia.Core.Modelos;

namespace Vigia.Infra;

/// <summary>Cláusula WHERE + parâmetros gerados a partir de um <see cref="FiltroEventos"/>.</summary>
public sealed record FiltroSql(string Where, IReadOnlyDictionary<string, object?> Parametros);

/// <summary>
/// Monta o WHERE da consulta de eventos de forma parametrizada (sem concatenar valores),
/// isolando a lógica para que possa ser testada sem banco.
/// </summary>
public static class ConstrutorFiltroSql
{
    public static FiltroSql Construir(FiltroEventos filtro)
    {
        var condicoes = new List<string>();
        var parametros = new Dictionary<string, object?>();

        if (filtro.DataInicio is { } inicio)
        {
            condicoes.Add("[OcorridoEm] >= @dataInicio");
            parametros["dataInicio"] = inicio;
        }
        if (filtro.DataFim is { } fim)
        {
            condicoes.Add("[OcorridoEm] <= @dataFim");
            parametros["dataFim"] = fim;
        }
        if (!string.IsNullOrWhiteSpace(filtro.Sistema))
        {
            condicoes.Add("[Sistema] = @sistema");
            parametros["sistema"] = filtro.Sistema.Trim();
        }
        if (!string.IsNullOrWhiteSpace(filtro.Host))
        {
            condicoes.Add("[Host] = @host");
            parametros["host"] = filtro.Host.Trim();
        }
        if (!string.IsNullOrWhiteSpace(filtro.Nivel))
        {
            condicoes.Add("[Nivel] = @nivel");
            parametros["nivel"] = filtro.Nivel.Trim();
        }
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            condicoes.Add("([Mensagem] LIKE @busca OR [ExcecaoTipo] LIKE @busca)");
            parametros["busca"] = $"%{filtro.Busca.Trim()}%";
        }

        var where = condicoes.Count > 0 ? "WHERE " + string.Join(" AND ", condicoes) : "";
        return new FiltroSql(where, parametros);
    }
}

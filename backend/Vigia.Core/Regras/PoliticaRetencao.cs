namespace Vigia.Core.Regras;

/// <summary>
/// Regra de retenção de logs. <c>RetencaoDias &lt;= 0</c> significa tempo indeterminado
/// (nada é apagado). O default do sistema é -1.
/// </summary>
public static class PoliticaRetencao
{
    public const int Indeterminado = -1;

    /// <summary>Indica se a limpeza deve ocorrer para a quantidade de dias informada.</summary>
    public static bool DeveLimpar(int retencaoDias) => retencaoDias > 0;

    /// <summary>
    /// Data de corte: eventos com <c>OcorridoEm</c> anterior a este valor podem ser removidos.
    /// Só faz sentido quando <see cref="DeveLimpar"/> for verdadeiro.
    /// </summary>
    public static DateTime DataCorte(int retencaoDias, DateTime agora)
    {
        if (!DeveLimpar(retencaoDias))
            throw new InvalidOperationException(
                "Retenção indeterminada: não há data de corte. Verifique DeveLimpar antes.");
        return agora.AddDays(-retencaoDias);
    }
}

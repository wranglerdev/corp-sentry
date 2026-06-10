namespace Vigia.Core.Regras;

/// <summary>
/// Resolve quantos dias de retenção valem, dando prioridade à variável de ambiente
/// VIGIA_RETENCAO_DIAS sobre o valor de configuração. Valor inválido cai no config.
/// </summary>
public static class ResolvedorRetencao
{
    public const string NomeVariavel = "VIGIA_RETENCAO_DIAS";

    public static int Resolver(int retencaoConfig, string? variavelAmbiente)
    {
        if (!string.IsNullOrWhiteSpace(variavelAmbiente) &&
            int.TryParse(variavelAmbiente.Trim(), out var dias))
            return dias;
        return retencaoConfig;
    }
}

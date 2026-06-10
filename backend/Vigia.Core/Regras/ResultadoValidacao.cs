namespace Vigia.Core.Regras;

/// <summary>Resultado de uma validação: válido ou com a lista de erros.</summary>
public sealed class ResultadoValidacao
{
    private readonly List<string> _erros = [];

    public bool Valido => _erros.Count == 0;
    public IReadOnlyList<string> Erros => _erros;

    public void Adicionar(string erro) => _erros.Add(erro);
}

namespace Vigia.Core.Modelos;

/// <summary>Níveis de severidade aceitos por um evento.</summary>
public static class Niveis
{
    public const string Erro = "Erro";
    public const string Aviso = "Aviso";
    public const string Info = "Info";

    public static readonly IReadOnlySet<string> Validos =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Erro, Aviso, Info };

    public static bool EhValido(string? nivel) =>
        !string.IsNullOrWhiteSpace(nivel) && Validos.Contains(nivel);
}

using System.Text.RegularExpressions;

namespace Vigia.Core.Regras;

/// <summary>
/// Gera o script idempotente de criação da tabela de eventos no SQLite, usando o nome
/// configurado. Mantém o SQL como única fonte da verdade junto aos repositórios.
/// </summary>
public static partial class GeradorScriptSql
{
    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]*$")]
    private static partial Regex NomeValido();

    /// <summary>Valida que o nome é um identificador SQL simples (evita injeção via config).</summary>
    public static void GarantirNomeValido(string nomeTabela)
    {
        if (string.IsNullOrWhiteSpace(nomeTabela) || !NomeValido().IsMatch(nomeTabela))
            throw new ArgumentException(
                $"Nome de tabela inválido: '{nomeTabela}'. Use apenas letras, números e '_'.",
                nameof(nomeTabela));
    }

    public static string Gerar(string nomeTabela)
    {
        GarantirNomeValido(nomeTabela);

        return $$"""
        -- Script gerado pelo Vigia. Revise os nomes antes de executar.
        CREATE TABLE IF NOT EXISTS [{{nomeTabela}}] (
            [Id]          INTEGER PRIMARY KEY AUTOINCREMENT,
            [Sistema]     TEXT NOT NULL,
            [Host]        TEXT NOT NULL,
            [Ambiente]    TEXT NULL,
            [Nivel]       TEXT NOT NULL,
            [Mensagem]    TEXT NOT NULL,
            [ExcecaoTipo] TEXT NULL,
            [StackTrace]  TEXT NULL,
            [Url]         TEXT NULL,
            [UsuarioApp]  TEXT NULL,
            [SessaoId]    TEXT NULL,
            [Breadcrumbs] TEXT NULL,
            [DadosExtras] TEXT NULL,
            [OcorridoEm]  TEXT NOT NULL,
            [RecebidoEm]  TEXT NOT NULL
        );

        CREATE INDEX IF NOT EXISTS [IX_{{nomeTabela}}_OcorridoEm] ON [{{nomeTabela}}] ([OcorridoEm] DESC);

        CREATE INDEX IF NOT EXISTS [IX_{{nomeTabela}}_Sistema] ON [{{nomeTabela}}] ([Sistema]);

        CREATE INDEX IF NOT EXISTS [IX_{{nomeTabela}}_Host] ON [{{nomeTabela}}] ([Host]);

        CREATE INDEX IF NOT EXISTS [IX_{{nomeTabela}}_Nivel] ON [{{nomeTabela}}] ([Nivel]);
        """;
    }
}

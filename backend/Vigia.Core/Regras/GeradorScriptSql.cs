using System.Text.RegularExpressions;

namespace Vigia.Core.Regras;

/// <summary>
/// Gera o script idempotente de criação da tabela de eventos no MSSQL, usando o nome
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
        IF OBJECT_ID(N'[dbo].[{{nomeTabela}}]', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[{{nomeTabela}}] (
                [Id]          BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [Sistema]     NVARCHAR(128)  NOT NULL,
                [Host]        NVARCHAR(256)  NOT NULL,
                [Ambiente]    NVARCHAR(64)   NULL,
                [Nivel]       NVARCHAR(16)   NOT NULL,
                [Mensagem]    NVARCHAR(MAX)  NOT NULL,
                [ExcecaoTipo] NVARCHAR(512)  NULL,
                [StackTrace]  NVARCHAR(MAX)  NULL,
                [Url]         NVARCHAR(2048) NULL,
                [UsuarioApp]  NVARCHAR(256)  NULL,
                [SessaoId]    NVARCHAR(128)  NULL,
                [Breadcrumbs] NVARCHAR(MAX)  NULL,
                [DadosExtras] NVARCHAR(MAX)  NULL,
                [OcorridoEm]  DATETIME2(3)   NOT NULL,
                [RecebidoEm]  DATETIME2(3)   NOT NULL
            );
        END;

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_{{nomeTabela}}_OcorridoEm')
            CREATE INDEX [IX_{{nomeTabela}}_OcorridoEm] ON [dbo].[{{nomeTabela}}] ([OcorridoEm] DESC);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_{{nomeTabela}}_Sistema')
            CREATE INDEX [IX_{{nomeTabela}}_Sistema] ON [dbo].[{{nomeTabela}}] ([Sistema]);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_{{nomeTabela}}_Host')
            CREATE INDEX [IX_{{nomeTabela}}_Host] ON [dbo].[{{nomeTabela}}] ([Host]);

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_{{nomeTabela}}_Nivel')
            CREATE INDEX [IX_{{nomeTabela}}_Nivel] ON [dbo].[{{nomeTabela}}] ([Nivel]);
        """;
    }
}

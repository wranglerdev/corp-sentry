-- Script gerado pelo Vigia. Revise os nomes antes de executar.
CREATE TABLE IF NOT EXISTS [VIGIA_EVENTOS] (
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

CREATE INDEX IF NOT EXISTS [IX_VIGIA_EVENTOS_OcorridoEm] ON [VIGIA_EVENTOS] ([OcorridoEm] DESC);

CREATE INDEX IF NOT EXISTS [IX_VIGIA_EVENTOS_Sistema] ON [VIGIA_EVENTOS] ([Sistema]);

CREATE INDEX IF NOT EXISTS [IX_VIGIA_EVENTOS_Host] ON [VIGIA_EVENTOS] ([Host]);

CREATE INDEX IF NOT EXISTS [IX_VIGIA_EVENTOS_Nivel] ON [VIGIA_EVENTOS] ([Nivel]);
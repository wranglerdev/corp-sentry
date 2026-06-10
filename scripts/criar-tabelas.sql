-- Script gerado pelo Vigia. Revise os nomes antes de executar.
IF OBJECT_ID(N'[dbo].[VIGIA_EVENTOS]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VIGIA_EVENTOS] (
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

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VIGIA_EVENTOS_OcorridoEm')
    CREATE INDEX [IX_VIGIA_EVENTOS_OcorridoEm] ON [dbo].[VIGIA_EVENTOS] ([OcorridoEm] DESC);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VIGIA_EVENTOS_Sistema')
    CREATE INDEX [IX_VIGIA_EVENTOS_Sistema] ON [dbo].[VIGIA_EVENTOS] ([Sistema]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VIGIA_EVENTOS_Host')
    CREATE INDEX [IX_VIGIA_EVENTOS_Host] ON [dbo].[VIGIA_EVENTOS] ([Host]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VIGIA_EVENTOS_Nivel')
    CREATE INDEX [IX_VIGIA_EVENTOS_Nivel] ON [dbo].[VIGIA_EVENTOS] ([Nivel]);
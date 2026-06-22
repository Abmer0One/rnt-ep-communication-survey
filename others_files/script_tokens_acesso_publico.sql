-- Script para criar a tabela TokensAcessoPublico
-- Execute este script no banco de dados RNTSurvey

USE [RNTSurvey];
GO

-- Criar tabela TokensAcessoPublico
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TokensAcessoPublico]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[TokensAcessoPublico] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [InqueritoId] INT NOT NULL,
        [Token] NVARCHAR(100) NOT NULL,
        [MaximoSubmissoes] INT NULL,
        [SubmissoesAtuais] INT NOT NULL DEFAULT 0,
        [Ativo] BIT NOT NULL DEFAULT 1,
        [DataExpiracao] DATETIME2 NULL,
        [Descricao] NVARCHAR(500) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [PK_TokensAcessoPublico] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_TokensAcessoPublico_Inqueritos] FOREIGN KEY ([InqueritoId]) 
            REFERENCES [dbo].[Inqueritos] ([Id]) ON DELETE CASCADE
    );

    -- Criar índice único para o Token
    CREATE UNIQUE INDEX [IX_TokensAcessoPublico_Token] 
        ON [dbo].[TokensAcessoPublico] ([Token]);

    -- Criar índice para InqueritoId
    CREATE INDEX [IX_TokensAcessoPublico_InqueritoId] 
        ON [dbo].[TokensAcessoPublico] ([InqueritoId]);

    PRINT 'Tabela TokensAcessoPublico criada com sucesso!';
END
ELSE
BEGIN
    PRINT 'A tabela TokensAcessoPublico já existe.';
END
GO

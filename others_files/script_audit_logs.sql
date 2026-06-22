-- Script para criar a tabela AuditLogs (Logs de Auditoria)
-- Execute este script no banco de dados RNTSurvey_Plataforma

USE [RNTSurvey_Plataforma];
GO

-- Criar tabela AuditLogs
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AuditLogs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AuditLogs] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [UsuarioId] INT NULL,
        [Acao] INT NOT NULL, -- 1=Create, 2=Update, 3=Delete, 4=Login, 5=Logout, 6=View, 7=Export, 8=Submit
        [Entidade] NVARCHAR(100) NOT NULL, -- Ex: "Inquerito", "Questao", "Usuario"
        [EntidadeId] INT NULL,
        [Descricao] NVARCHAR(500) NULL, -- Descrição legível da ação
        [DadosAntigos] NVARCHAR(MAX) NULL, -- JSON dos dados antes da alteração
        [DadosNovos] NVARCHAR(MAX) NULL, -- JSON dos dados após a alteração
        [EnderecoIP] NVARCHAR(50) NULL,
        [UserAgent] NVARCHAR(500) NULL,
        [UserName] NVARCHAR(200) NULL, -- Nome do usuário para facilitar consultas
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AuditLogs_Usuarios] FOREIGN KEY ([UsuarioId]) 
            REFERENCES [dbo].[Usuarios] ([Id]) ON DELETE SET NULL
    );

    -- Criar índices para melhorar performance das consultas
    CREATE INDEX [IX_AuditLogs_UsuarioId] 
        ON [dbo].[AuditLogs] ([UsuarioId]);

    CREATE INDEX [IX_AuditLogs_Entidade] 
        ON [dbo].[AuditLogs] ([Entidade]);

    CREATE INDEX [IX_AuditLogs_EntidadeId] 
        ON [dbo].[AuditLogs] ([EntidadeId]);

    CREATE INDEX [IX_AuditLogs_Acao] 
        ON [dbo].[AuditLogs] ([Acao]);

    CREATE INDEX [IX_AuditLogs_CreatedAt] 
        ON [dbo].[AuditLogs] ([CreatedAt] DESC);

    -- Índice composto para consultas frequentes
    CREATE INDEX [IX_AuditLogs_UsuarioId_CreatedAt] 
        ON [dbo].[AuditLogs] ([UsuarioId], [CreatedAt] DESC);

    PRINT 'Tabela AuditLogs criada com sucesso!';
    PRINT '';
    PRINT 'Índices criados:';
    PRINT '  - IX_AuditLogs_UsuarioId';
    PRINT '  - IX_AuditLogs_Entidade';
    PRINT '  - IX_AuditLogs_EntidadeId';
    PRINT '  - IX_AuditLogs_Acao';
    PRINT '  - IX_AuditLogs_CreatedAt';
    PRINT '  - IX_AuditLogs_UsuarioId_CreatedAt';
END
ELSE
BEGIN
    PRINT 'A tabela AuditLogs já existe.';
END
GO

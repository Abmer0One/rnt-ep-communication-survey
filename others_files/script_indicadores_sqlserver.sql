-- =============================================
-- SCRIPT: Criar tabelas de Indicadores e GruposQuestoes
-- Base de dados: RNTSurvey_Plataforma
-- =============================================

USE [RNTSurvey_Plataforma]
GO

-- =============================================
-- 1. TABELA: Indicadores
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Indicadores')
BEGIN
    CREATE TABLE [dbo].[Indicadores](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Nome] [nvarchar](200) NOT NULL,
        [Descricao] [nvarchar](500) NULL,
        [FormulaCalculo] [nvarchar](500) NULL,
        [Ativo] [bit] NOT NULL,
        [CreatedAt] [datetime2](7) NOT NULL,
        [UpdatedAt] [datetime2](7) NULL,
    PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
    
    PRINT 'Tabela Indicadores criada com sucesso.'
END
ELSE
BEGIN
    PRINT 'Tabela Indicadores ja existe.'
END
GO

-- Adicionar defaults a Indicadores
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Indicadores')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.default_constraints WHERE name = 'DF_Indicadores_Ativo')
        ALTER TABLE [dbo].[Indicadores] ADD CONSTRAINT [DF_Indicadores_Ativo] DEFAULT ((1)) FOR [Ativo]
    
    IF NOT EXISTS (SELECT * FROM sys.default_constraints WHERE name = 'DF_Indicadores_CreatedAt')
        ALTER TABLE [dbo].[Indicadores] ADD CONSTRAINT [DF_Indicadores_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt]
END
GO

-- =============================================
-- 2. TABELA: GruposQuestoes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GruposQuestoes')
BEGIN
    CREATE TABLE [dbo].[GruposQuestoes](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [InqueritoId] [int] NOT NULL,
        [IndicadorId] [int] NOT NULL,
        [Ordem] [int] NOT NULL,
        [TituloPersonalizado] [nvarchar](200) NULL,
        [CreatedAt] [datetime2](7) NOT NULL,
        [UpdatedAt] [datetime2](7) NULL,
    PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]
    
    PRINT 'Tabela GruposQuestoes criada com sucesso.'
END
ELSE
BEGIN
    PRINT 'Tabela GruposQuestoes ja existe.'
END
GO

-- Adicionar defaults a GruposQuestoes
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GruposQuestoes')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.default_constraints WHERE name = 'DF_GruposQuestoes_Ordem')
        ALTER TABLE [dbo].[GruposQuestoes] ADD CONSTRAINT [DF_GruposQuestoes_Ordem] DEFAULT ((0)) FOR [Ordem]
    
    IF NOT EXISTS (SELECT * FROM sys.default_constraints WHERE name = 'DF_GruposQuestoes_CreatedAt')
        ALTER TABLE [dbo].[GruposQuestoes] ADD CONSTRAINT [DF_GruposQuestoes_CreatedAt] DEFAULT (getutcdate()) FOR [CreatedAt]
END
GO

-- =============================================
-- 3. FOREIGN KEYS: GruposQuestoes
-- =============================================
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GruposQuestoes')
BEGIN
    -- FK para Inqueritos
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_GruposQuestoes_Inqueritos')
    BEGIN
        ALTER TABLE [dbo].[GruposQuestoes] WITH CHECK ADD CONSTRAINT [FK_GruposQuestoes_Inqueritos] 
        FOREIGN KEY([InqueritoId]) REFERENCES [dbo].[Inqueritos] ([Id])
        PRINT 'FK GruposQuestoes -> Inqueritos criada.'
    END
    
    -- FK para Indicadores
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_GruposQuestoes_Indicadores')
    BEGIN
        ALTER TABLE [dbo].[GruposQuestoes] WITH CHECK ADD CONSTRAINT [FK_GruposQuestoes_Indicadores] 
        FOREIGN KEY([IndicadorId]) REFERENCES [dbo].[Indicadores] ([Id])
        PRINT 'FK GruposQuestoes -> Indicadores criada.'
    END
END
GO

-- =============================================
-- 4. INDICES: GruposQuestoes
-- =============================================
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GruposQuestoes')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GruposQuestoes_InqueritoId' AND object_id = OBJECT_ID('GruposQuestoes'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_GruposQuestoes_InqueritoId] ON [dbo].[GruposQuestoes]([InqueritoId])
        PRINT 'Indice IX_GruposQuestoes_InqueritoId criado.'
    END
    
    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GruposQuestoes_IndicadorId' AND object_id = OBJECT_ID('GruposQuestoes'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_GruposQuestoes_IndicadorId] ON [dbo].[GruposQuestoes]([IndicadorId])
        PRINT 'Indice IX_GruposQuestoes_IndicadorId criado.'
    END
END
GO

-- =============================================
-- 5. ADICIONAR COLUNA: TemIndicadores em Inqueritos
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'TemIndicadores' AND object_id = OBJECT_ID('Inqueritos'))
BEGIN
    ALTER TABLE [dbo].[Inqueritos] ADD [TemIndicadores] [bit] NOT NULL CONSTRAINT [DF_Inqueritos_TemIndicadores] DEFAULT ((0))
    PRINT 'Coluna TemIndicadores adicionada a Inqueritos.'
END
ELSE
BEGIN
    PRINT 'Coluna TemIndicadores ja existe em Inqueritos.'
END
GO

-- =============================================
-- 6. ADICIONAR COLUNA: GrupoQuestoesId em Questoes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'GrupoQuestoesId' AND object_id = OBJECT_ID('Questoes'))
BEGIN
    ALTER TABLE [dbo].[Questoes] ADD [GrupoQuestoesId] [int] NULL
    PRINT 'Coluna GrupoQuestoesId adicionada a Questoes.'
END
ELSE
BEGIN
    PRINT 'Coluna GrupoQuestoesId ja existe em Questoes.'
END
GO

-- =============================================
-- 7. FOREIGN KEY: Questoes -> GruposQuestoes
-- =============================================
IF EXISTS (SELECT * FROM sys.columns WHERE name = 'GrupoQuestoesId' AND object_id = OBJECT_ID('Questoes'))
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Questoes_GruposQuestoes')
    BEGIN
        ALTER TABLE [dbo].[Questoes] WITH CHECK ADD CONSTRAINT [FK_Questoes_GruposQuestoes] 
        FOREIGN KEY([GrupoQuestoesId]) REFERENCES [dbo].[GruposQuestoes] ([Id])
        PRINT 'FK Questoes -> GruposQuestoes criada.'
    END
    
    -- Index para a FK
    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Questoes_GrupoQuestoesId' AND object_id = OBJECT_ID('Questoes'))
    BEGIN
        CREATE NONCLUSTERED INDEX [IX_Questoes_GrupoQuestoesId] ON [dbo].[Questoes]([GrupoQuestoesId])
        PRINT 'Indice IX_Questoes_GrupoQuestoesId criado.'
    END
END
GO

-- =============================================
-- 8. REGISTRAR MIGRATION (opcional - para EF Core)
-- =============================================
IF EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[__EFMigrationsHistory] WHERE MigrationId = '20260309110035_AdicionarIndicadoresEGruposQuestoes')
    BEGIN
        INSERT INTO [dbo].[__EFMigrationsHistory] (MigrationId, ProductVersion)
        VALUES ('20260309110035_AdicionarIndicadoresEGruposQuestoes', '8.0.0')
        PRINT 'Migration registrada na tabela de historico.'
    END
END
GO

-- =============================================
-- 9. INSERIR INDICADORES DE EXEMPLO (opcional)
-- =============================================
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Indicadores')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[Indicadores] WHERE Nome = 'Satisfacao Geral')
    BEGIN
        INSERT INTO [dbo].[Indicadores] ([Nome], [Descricao], [Ativo])
        VALUES ('Satisfacao Geral', 'Mede o nivel geral de satisfacao', 1)
        PRINT 'Indicador Satisfacao Geral criado.'
    END
    
    IF NOT EXISTS (SELECT * FROM [dbo].[Indicadores] WHERE Nome = 'Qualidade de Servicos')
    BEGIN
        INSERT INTO [dbo].[Indicadores] ([Nome], [Descricao], [Ativo])
        VALUES ('Qualidade de Servicos', 'Avalia a qualidade dos servicos prestados', 1)
        PRINT 'Indicador Qualidade de Servicos criado.'
    END
    
    IF NOT EXISTS (SELECT * FROM [dbo].[Indicadores] WHERE Nome = 'Ambiente de Trabalho')
    BEGIN
        INSERT INTO [dbo].[Indicadores] ([Nome], [Descricao], [Ativo])
        VALUES ('Ambiente de Trabalho', 'Avaliacao do ambiente e condicoes de trabalho', 1)
        PRINT 'Indicador Ambiente de Trabalho criado.'
    END
END
GO

PRINT ''
PRINT '=========================================='
PRINT 'SCRIPT EXECUTADO COM SUCESSO!'
PRINT '=========================================='
PRINT ''
PRINT 'Tabelas criadas:'
PRINT '  - Indicadores'
PRINT '  - GruposQuestoes'
PRINT ''
PRINT 'Colunas adicionadas:'
PRINT '  - Inqueritos.TemIndicadores'
PRINT '  - Questoes.GrupoQuestoesId'
PRINT ''
PRINT 'Indicadores de exemplo criados:'
PRINT '  - Satisfacao Geral'
PRINT '  - Qualidade de Servicos'
PRINT '  - Ambiente de Trabalho'
PRINT '=========================================='
GO

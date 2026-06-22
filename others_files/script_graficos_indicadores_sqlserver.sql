-- =====================================================
-- Script para adicionar configuração de gráficos aos indicadores
-- Database: RNTSurvey_Plataforma
-- =====================================================

USE [RNTSurvey_Plataforma];
GO

-- =====================================================
-- 1. Adicionar colunas à tabela Indicadores
-- =====================================================

-- Adicionar coluna TipoGrafico (int, default 2 = Barra)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Indicadores' AND COLUMN_NAME = 'TipoGrafico'
)
BEGIN
    ALTER TABLE [dbo].[Indicadores] 
    ADD [TipoGrafico] INT NOT NULL DEFAULT 2;
    PRINT 'Coluna TipoGrafico adicionada à tabela Indicadores';
END
ELSE
BEGIN
    PRINT 'Coluna TipoGrafico já existe';
END
GO

-- Adicionar coluna CorPrimaria (nvarchar(7), default #007bff)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Indicadores' AND COLUMN_NAME = 'CorPrimaria'
)
BEGIN
    ALTER TABLE [dbo].[Indicadores] 
    ADD [CorPrimaria] NVARCHAR(7) NOT NULL DEFAULT '#007bff';
    PRINT 'Coluna CorPrimaria adicionada à tabela Indicadores';
END
ELSE
BEGIN
    PRINT 'Coluna CorPrimaria já existe';
END
GO

-- Adicionar coluna CorSecundaria (nvarchar(7), default #6c757d)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Indicadores' AND COLUMN_NAME = 'CorSecundaria'
)
BEGIN
    ALTER TABLE [dbo].[Indicadores] 
    ADD [CorSecundaria] NVARCHAR(7) NOT NULL DEFAULT '#6c757d';
    PRINT 'Coluna CorSecundaria adicionada à tabela Indicadores';
END
ELSE
BEGIN
    PRINT 'Coluna CorSecundaria já existe';
END
GO

-- =====================================================
-- 2. Atualizar valores padrão para indicadores existentes
-- =====================================================

UPDATE [dbo].[Indicadores]
SET [TipoGrafico] = 2,
    [CorPrimaria] = '#007bff',
    [CorSecundaria] = '#6c757d'
WHERE [TipoGrafico] IS NULL 
   OR [CorPrimaria] IS NULL 
   OR [CorSecundaria] IS NULL;

PRINT 'Valores padrão atualizados para indicadores existentes';
GO

-- =====================================================
-- 3. Criar índices para melhorar performance
-- =====================================================

-- Índice para TipoGrafico
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Indicadores_TipoGrafico' AND object_id = OBJECT_ID('Indicadores')
)
BEGIN
    CREATE INDEX [IX_Indicadores_TipoGrafico] ON [dbo].[Indicadores]([TipoGrafico]);
    PRINT 'Índice IX_Indicadores_TipoGrafico criado';
END
ELSE
BEGIN
    PRINT 'Índice IX_Indicadores_TipoGrafico já existe';
END
GO

-- =====================================================
-- 4. Atualizar indicadores de exemplo com configurações específicas
-- =====================================================

-- Satisfação Geral -> Gráfico de Barra
UPDATE [dbo].[Indicadores]
SET [TipoGrafico] = 2,
    [CorPrimaria] = '#28a745',
    [CorSecundaria] = '#20c997'
WHERE [Nome] LIKE '%Satisfa%';

-- Qualidade de Serviços -> Gráfico de Pizza
UPDATE [dbo].[Indicadores]
SET [TipoGrafico] = 1,
    [CorPrimaria] = '#007bff',
    [CorSecundaria] = '#6c757d'
WHERE [Nome] LIKE '%Qualidade%';

-- Ambiente de Trabalho -> Gráfico de Radar
UPDATE [dbo].[Indicadores]
SET [TipoGrafico] = 5,
    [CorPrimaria] = '#ffc107',
    [CorSecundaria] = '#fd7e14'
WHERE [Nome] LIKE '%Ambiente%';

PRINT 'Configurações específicas aplicadas aos indicadores de exemplo';
GO

-- =====================================================
-- 5. Verificação final
-- =====================================================

SELECT 
    [Id],
    [Nome],
    [TipoGrafico],
    [CorPrimaria],
    [CorSecundaria]
FROM [dbo].[Indicadores]
ORDER BY [Id];

PRINT 'Script executado com sucesso!';
GO

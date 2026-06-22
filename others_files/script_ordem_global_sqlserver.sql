-- =====================================================
-- Script para adicionar OrdemGlobal à tabela Questoes
-- Database: RNTSurvey_Plataforma
-- =====================================================

USE [RNTSurvey_Plataforma];
GO

-- Adicionar coluna OrdemGlobal (int, nullable)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Questoes' AND COLUMN_NAME = 'OrdemGlobal'
)
BEGIN
    ALTER TABLE [dbo].[Questoes] 
    ADD [OrdemGlobal] INT NULL;
    PRINT 'Coluna OrdemGlobal adicionada à tabela Questoes';
END
ELSE
BEGIN
    PRINT 'Coluna OrdemGlobal já existe';
END
GO

-- Inicializar OrdemGlobal com valores baseados em Ordem para questões sem indicador
UPDATE [dbo].[Questoes]
SET [OrdemGlobal] = [Ordem] + 1000
WHERE [GrupoQuestoesId] IS NULL AND [OrdemGlobal] IS NULL;

PRINT 'OrdemGlobal inicializada para questões independentes';
GO

-- Verificação final
SELECT 
    [Id],
    [Texto],
    [Ordem],
    [OrdemGlobal],
    [GrupoQuestoesId]
FROM [dbo].[Questoes]
ORDER BY [InqueritoId], [OrdemGlobal], [Ordem];

PRINT 'Script executado com sucesso!';
GO

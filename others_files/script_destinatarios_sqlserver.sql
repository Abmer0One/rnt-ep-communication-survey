-- =====================================================
-- Script para adicionar TotalDestinatariosEsperados à tabela Inqueritos
-- Database: RNTSurvey_Plataforma
-- =====================================================

USE [RNTSurvey_Plataforma];
GO

-- Adicionar coluna TotalDestinatariosEsperados (int, nullable)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Inqueritos' AND COLUMN_NAME = 'TotalDestinatariosEsperados'
)
BEGIN
    ALTER TABLE [dbo].[Inqueritos] 
    ADD [TotalDestinatariosEsperados] INT NULL;
    PRINT 'Coluna TotalDestinatariosEsperados adicionada à tabela Inqueritos';
END
ELSE
BEGIN
    PRINT 'Coluna TotalDestinatariosEsperados já existe';
END
GO

-- Verificação final
SELECT 
    [Id],
    [Titulo],
    [TotalDestinatariosEsperados]
FROM [dbo].[Inqueritos]
ORDER BY [Id];

PRINT 'Script executado com sucesso!';
GO

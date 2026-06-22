-- =====================================================
-- Script para adicionar campos de Fichas por Área
-- Database: RNTSurvey_Plataforma
-- =====================================================

USE [RNTSurvey_Plataforma];
GO

-- 1. Adicionar TotalColaboradores à tabela Areas
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Areas' AND COLUMN_NAME = 'TotalColaboradores'
)
BEGIN
    ALTER TABLE [dbo].[Areas] 
    ADD [TotalColaboradores] INT NOT NULL DEFAULT 0;
    PRINT 'Coluna TotalColaboradores adicionada à tabela Areas';
END
ELSE
BEGIN
    PRINT 'Coluna TotalColaboradores já existe';
END
GO

-- 2. Adicionar campos para ficha física recebida à tabela FichasFisicas
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'PdfPreenchido'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [PdfPreenchido] VARBINARY(MAX) NULL;
    PRINT 'Coluna PdfPreenchido adicionada à tabela FichasFisicas';
END
ELSE
BEGIN
    PRINT 'Coluna PdfPreenchido já existe';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'DataRecebimento'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [DataRecebimento] DATETIME2 NULL;
    PRINT 'Coluna DataRecebimento adicionada à tabela FichasFisicas';
END
ELSE
BEGIN
    PRINT 'Coluna DataRecebimento já existe';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'RecebidoPor'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [RecebidoPor] NVARCHAR(200) NULL;
    PRINT 'Coluna RecebidoPor adicionada à tabela FichasFisicas';
END
ELSE
BEGIN
    PRINT 'Coluna RecebidoPor já existe';
END
GO

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'RespostasTranscritas'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [RespostasTranscritas] BIT NOT NULL DEFAULT 0;
    PRINT 'Coluna RespostasTranscritas adicionada à tabela FichasFisicas';
END
ELSE
BEGIN
    PRINT 'Coluna RespostasTranscritas já existe';
END
GO

-- 2.5 Adicionar RespostaInqueritoId
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'RespostaInqueritoId'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [RespostaInqueritoId] INT NULL;
    PRINT 'Coluna RespostaInqueritoId adicionada à tabela FichasFisicas';
END
ELSE
BEGIN
    PRINT 'Coluna RespostaInqueritoId já existe';
END
GO

-- 3. Verificar se AreaId existe em FichasFisicas (deve existir, mas confirmar)
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'FichasFisicas' AND COLUMN_NAME = 'AreaId'
)
BEGIN
    ALTER TABLE [dbo].[FichasFisicas] 
    ADD [AreaId] INT NULL;
    PRINT 'Coluna AreaId adicionada à tabela FichasFisicas';
    
    -- Adicionar FK se não existir
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
        WHERE CONSTRAINT_NAME = 'FK_FichasFisicas_Areas'
    )
    BEGIN
        ALTER TABLE [dbo].[FichasFisicas]
        ADD CONSTRAINT [FK_FichasFisicas_Areas] 
        FOREIGN KEY ([AreaId]) REFERENCES [dbo].[Areas]([Id]);
        PRINT 'Foreign Key FK_FichasFisicas_Areas adicionada';
    END
END
ELSE
BEGIN
    PRINT 'Coluna AreaId já existe';
END
GO

-- 4. Verificação final
SELECT 
    'Areas' AS Tabela,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Areas'
AND COLUMN_NAME IN ('TotalColaboradores')

UNION ALL

SELECT 
    'FichasFisicas' AS Tabela,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'FichasFisicas'
AND COLUMN_NAME IN ('AreaId', 'PdfPreenchido', 'DataRecebimento', 'RecebidoPor', 'RespostasTranscritas', 'RespostaInqueritoId')
ORDER BY Tabela, COLUMN_NAME;

PRINT 'Script executado com sucesso!';
GO

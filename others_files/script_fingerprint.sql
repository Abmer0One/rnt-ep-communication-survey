-- Script para criar tabela RespostasFingerprint
-- Execute no SQL Server Management Studio

USE RNTSurvey_Plataforma;
GO

-- Remover constraint foreign key se existir
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_RespostaFingerprint_Inquerito')
    ALTER TABLE RespostaFingerprints DROP CONSTRAINT FK_RespostaFingerprint_Inquerito;
GO

-- Verificar se a tabela antiga existe e apagar
IF OBJECT_ID('RespostaFingerprints', 'U') IS NOT NULL
    DROP TABLE RespostaFingerprints;
GO

-- Verificar se a tabela já existe e apagar
IF OBJECT_ID('RespostasFingerprint', 'U') IS NOT NULL
    DROP TABLE RespostasFingerprint;
GO

-- Criar tabela RespostasFingerprint (nome igual ao DbSet no EF Core)
CREATE TABLE RespostasFingerprint (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InqueritoId INT NOT NULL,
    Fingerprint NVARCHAR(255) NOT NULL,
    IpAddress NVARCHAR(50) NULL,
    DataResposta DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RespostaInqueritoId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_RespostasFingerprint_Inquerito FOREIGN KEY (InqueritoId) REFERENCES Inqueritos(Id) ON DELETE CASCADE
);
GO

-- Criar índice único para evitar duplicados
CREATE UNIQUE INDEX IX_RespostasFingerprint_Inquerito_Fingerprint 
ON RespostasFingerprint(InqueritoId, Fingerprint);
GO

-- Criar índice para consultas rápidas
CREATE INDEX IX_RespostasFingerprint_Fingerprint 
ON RespostasFingerprint(Fingerprint);
GO

PRINT 'Tabela RespostasFingerprint criada com sucesso!';
GO

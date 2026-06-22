-- Script para adicionar tabelas de Indicadores e GruposQuestoes
-- Executar manualmente na base de dados RNTSurvey_Plataforma

-- Tabela Indicadores
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Indicadores')
BEGIN
    CREATE TABLE Indicadores (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nome NVARCHAR(200) NOT NULL,
        Descricao NVARCHAR(500) NULL,
        FormulaCalculo NVARCHAR(500) NULL,
        Ativo BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL
    );
END

-- Tabela GruposQuestoes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GruposQuestoes')
BEGIN
    CREATE TABLE GruposQuestoes (
        Id INT PRIMARY KEY IDENTITY(1,1),
        InqueritoId INT NOT NULL,
        IndicadorId INT NOT NULL,
        Ordem INT NOT NULL DEFAULT 0,
        TituloPersonalizado NVARCHAR(200) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_GruposQuestoes_Inqueritos FOREIGN KEY (InqueritoId) REFERENCES Inqueritos(Id),
        CONSTRAINT FK_GruposQuestoes_Indicadores FOREIGN KEY (IndicadorId) REFERENCES Indicadores(Id)
    );
END

-- Adicionar coluna TemIndicadores à tabela Inqueritos
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'TemIndicadores' AND object_id = OBJECT_ID('Inqueritos'))
BEGIN
    ALTER TABLE Inqueritos ADD TemIndicadores BIT NOT NULL DEFAULT 0;
END

-- Adicionar coluna GrupoQuestoesId à tabela Questoes
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'GrupoQuestoesId' AND object_id = OBJECT_ID('Questoes'))
BEGIN
    ALTER TABLE Questoes ADD GrupoQuestoesId INT NULL;
    ALTER TABLE Questoes ADD CONSTRAINT FK_Questoes_GruposQuestoes FOREIGN KEY (GrupoQuestoesId) REFERENCES GruposQuestoes(Id);
END

-- Criar índices
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GruposQuestoes_InqueritoId' AND object_id = OBJECT_ID('GruposQuestoes'))
BEGIN
    CREATE INDEX IX_GruposQuestoes_InqueritoId ON GruposQuestoes(InqueritoId);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GruposQuestoes_IndicadorId' AND object_id = OBJECT_ID('GruposQuestoes'))
BEGIN
    CREATE INDEX IX_GruposQuestoes_IndicadorId ON GruposQuestoes(IndicadorId);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Questoes_GrupoQuestoesId' AND object_id = OBJECT_ID('Questoes'))
BEGIN
    CREATE INDEX IX_Questoes_GrupoQuestoesId ON Questoes(GrupoQuestoesId);
END

-- Registrar migration na tabela de histórico
IF NOT EXISTS (SELECT * FROM __EFMigrationsHistory WHERE MigrationId = '20260309110035_AdicionarIndicadoresEGruposQuestoes')
BEGIN
    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES ('20260309110035_AdicionarIndicadoresEGruposQuestoes', '8.0.0');
END

PRINT 'Script executado com sucesso!';

-- =============================================
-- RNTSurvey_Plataforma - Script de Criação da Base de Dados
-- Plataforma de Inquéritos RNT-EP
-- Versão: 1.0
-- =============================================

-- Criar a base de dados
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RNTSurvey_Plataforma')
BEGIN
    CREATE DATABASE RNTSurvey_Plataforma;
END
GO

USE RNTSurvey_Plataforma;
GO

-- =============================================
-- TABELA: Areas
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Areas')
BEGIN
    CREATE TABLE Areas (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome NVARCHAR(200) NOT NULL,
        Codigo NVARCHAR(50) NOT NULL,
        Descricao NVARCHAR(500) NULL,
        Ativa BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_Areas_Codigo UNIQUE (Codigo)
    );
END
GO

CREATE INDEX IX_Areas_Ativa ON Areas(Ativa);
GO

-- =============================================
-- TABELA: Usuarios
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL,
        Nome NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Role INT NOT NULL, -- 1=Admin, 2=Gestor
        AreaId INT NULL,
        Ativo BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_Usuarios_Username UNIQUE (Username),
        CONSTRAINT UQ_Usuarios_Email UNIQUE (Email),
        CONSTRAINT FK_Usuarios_Areas FOREIGN KEY (AreaId) REFERENCES Areas(Id) ON DELETE SET NULL
    );
END
GO

CREATE INDEX IX_Usuarios_AreaId ON Usuarios(AreaId);
CREATE INDEX IX_Usuarios_Ativo ON Usuarios(Ativo);
CREATE INDEX IX_Usuarios_Role ON Usuarios(Role);
GO

-- =============================================
-- TABELA: Inqueritos
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Inqueritos')
BEGIN
    CREATE TABLE Inqueritos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Titulo NVARCHAR(300) NOT NULL,
        Descricao NVARCHAR(1000) NULL,
        TextoBoasVindas NVARCHAR(MAX) NOT NULL,
        TextoEnquadramento NVARCHAR(MAX) NOT NULL,
        AreaId INT NOT NULL,
        DataInicio DATETIME2 NOT NULL,
        DataFim DATETIME2 NOT NULL,
        TokenPublico NVARCHAR(50) NOT NULL,
        Ativo BIT NOT NULL DEFAULT 1,
        CreatedBy INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_Inqueritos_TokenPublico UNIQUE (TokenPublico),
        CONSTRAINT FK_Inqueritos_Areas FOREIGN KEY (AreaId) REFERENCES Areas(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Inqueritos_Usuarios FOREIGN KEY (CreatedBy) REFERENCES Usuarios(Id)
    );
END
GO

CREATE INDEX IX_Inqueritos_AreaId ON Inqueritos(AreaId);
CREATE INDEX IX_Inqueritos_Ativo ON Inqueritos(Ativo);
CREATE INDEX IX_Inqueritos_DataInicio ON Inqueritos(DataInicio);
CREATE INDEX IX_Inqueritos_DataFim ON Inqueritos(DataFim);
CREATE INDEX IX_Inqueritos_CreatedBy ON Inqueritos(CreatedBy);
GO

-- =============================================
-- TABELA: Questoes
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Questoes')
BEGIN
    CREATE TABLE Questoes (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        InqueritoId INT NOT NULL,
        Texto NVARCHAR(500) NOT NULL,
        TipoPergunta INT NOT NULL, -- 1=EscolhaUnica, 2=EscolhaMultipla, 3=TextoLivre, 4=EscalaAvaliacao
        Ordem INT NOT NULL DEFAULT 0,
        Obrigatoria BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Questoes_Inqueritos FOREIGN KEY (InqueritoId) REFERENCES Inqueritos(Id) ON DELETE CASCADE
    );
END
GO

CREATE INDEX IX_Questoes_InqueritoId ON Questoes(InqueritoId);
CREATE INDEX IX_Questoes_Ordem ON Questoes(Ordem);
CREATE INDEX IX_Questoes_TipoPergunta ON Questoes(TipoPergunta);
GO

-- =============================================
-- TABELA: OpcoesResposta
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OpcoesResposta')
BEGIN
    CREATE TABLE OpcoesResposta (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        QuestaoId INT NOT NULL,
        Texto NVARCHAR(300) NOT NULL,
        ValorNumerico INT NULL,
        Ordem INT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_OpcoesResposta_Questoes FOREIGN KEY (QuestaoId) REFERENCES Questoes(Id) ON DELETE CASCADE
    );
END
GO

CREATE INDEX IX_OpcoesResposta_QuestaoId ON OpcoesResposta(QuestaoId);
CREATE INDEX IX_OpcoesResposta_Ordem ON OpcoesResposta(Ordem);
GO

-- =============================================
-- TABELA: ConfiguracoesGrafico
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ConfiguracoesGrafico')
BEGIN
    CREATE TABLE ConfiguracoesGrafico (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        QuestaoId INT NOT NULL,
        TipoGrafico INT NOT NULL DEFAULT 1, -- 1=Pizza, 2=Barra, 3=Linha, 4=Donut, 5=Radar
        CorPrimaria NVARCHAR(20) NOT NULL DEFAULT '#007bff',
        CorSecundaria NVARCHAR(20) NOT NULL DEFAULT '#6c757d',
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_ConfiguracoesGrafico_QuestaoId UNIQUE (QuestaoId),
        CONSTRAINT FK_ConfiguracoesGrafico_Questoes FOREIGN KEY (QuestaoId) REFERENCES Questoes(Id) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- TABELA: FichasFisicas
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FichasFisicas')
BEGIN
    CREATE TABLE FichasFisicas (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        InqueritoId INT NOT NULL,
        CodigoUnico NVARCHAR(50) NOT NULL,
        AreaId INT NULL,
        QRCode NVARCHAR(MAX) NULL,
        DataGeracao DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        DataPreenchimento DATETIME2 NULL,
        Preenchida BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT UQ_FichasFisicas_CodigoUnico UNIQUE (CodigoUnico),
        CONSTRAINT FK_FichasFisicas_Inqueritos FOREIGN KEY (InqueritoId) REFERENCES Inqueritos(Id) ON DELETE CASCADE,
        CONSTRAINT FK_FichasFisicas_Areas FOREIGN KEY (AreaId) REFERENCES Areas(Id) ON DELETE SET NULL
    );
END
GO

CREATE INDEX IX_FichasFisicas_InqueritoId ON FichasFisicas(InqueritoId);
CREATE INDEX IX_FichasFisicas_AreaId ON FichasFisicas(AreaId);
CREATE INDEX IX_FichasFisicas_Preenchida ON FichasFisicas(Preenchida);
GO

-- =============================================
-- TABELA: RespostasInquerito
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RespostasInquerito')
BEGIN
    CREATE TABLE RespostasInquerito (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        InqueritoId INT NOT NULL,
        DataResposta DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        IpAddress NVARCHAR(50) NULL,
        FichaFisicaId INT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_RespostasInquerito_Inqueritos FOREIGN KEY (InqueritoId) REFERENCES Inqueritos(Id) ON DELETE CASCADE,
        CONSTRAINT FK_RespostasInquerito_FichasFisicas FOREIGN KEY (FichaFisicaId) REFERENCES FichasFisicas(Id) ON DELETE SET NULL
    );
END
GO

CREATE INDEX IX_RespostasInquerito_InqueritoId ON RespostasInquerito(InqueritoId);
CREATE INDEX IX_RespostasInquerito_FichaFisicaId ON RespostasInquerito(FichaFisicaId);
CREATE INDEX IX_RespostasInquerito_DataResposta ON RespostasInquerito(DataResposta);
GO

-- =============================================
-- TABELA: RespostasDetalhe
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RespostasDetalhe')
BEGIN
    CREATE TABLE RespostasDetalhe (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        RespostaInqueritoId INT NOT NULL,
        QuestaoId INT NOT NULL,
        ValorTexto NVARCHAR(MAX) NULL,
        ValorNumerico INT NULL,
        OpcaoRespostaId INT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_RespostasDetalhe_RespostasInquerito FOREIGN KEY (RespostaInqueritoId) REFERENCES RespostasInquerito(Id) ON DELETE CASCADE,
        CONSTRAINT FK_RespostasDetalhe_Questoes FOREIGN KEY (QuestaoId) REFERENCES Questoes(Id),
        CONSTRAINT FK_RespostasDetalhe_OpcoesResposta FOREIGN KEY (OpcaoRespostaId) REFERENCES OpcoesResposta(Id) ON DELETE SET NULL
    );
END
GO

CREATE INDEX IX_RespostasDetalhe_RespostaInqueritoId ON RespostasDetalhe(RespostaInqueritoId);
CREATE INDEX IX_RespostasDetalhe_QuestaoId ON RespostasDetalhe(QuestaoId);
CREATE INDEX IX_RespostasDetalhe_OpcaoRespostaId ON RespostasDetalhe(OpcaoRespostaId);
GO

-- =============================================
-- DADOS INICIAIS
-- =============================================

-- Inserir áreas de exemplo
IF NOT EXISTS (SELECT 1 FROM Areas)
BEGIN
    INSERT INTO Areas (Nome, Codigo, Descricao, Ativa) VALUES
    ('Recursos Humanos', 'RH', 'Departamento de Recursos Humanos', 1),
    ('Tecnologia da Informação', 'TI', 'Departamento de TI', 1),
    ('Financeiro', 'FIN', 'Departamento Financeiro', 1),
    ('Comercial', 'COM', 'Departamento Comercial', 1),
    ('Operações', 'OPS', 'Departamento de Operações', 1);
END
GO

-- Inserir utilizador admin inicial (será atualizado após primeiro login no AD)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Username = 'admin')
BEGIN
    DECLARE @AreaId INT = (SELECT TOP 1 Id FROM Areas);
    
    INSERT INTO Usuarios (Username, Nome, Email, Role, AreaId, Ativo) VALUES
    ('admin', 'Administrador do Sistema', 'admin@rnt.co.ao', 1, @AreaId, 1);
END
GO

-- =============================================
-- STORED PROCEDURES ÚTEIS
-- =============================================

-- Procedure para obter estatísticas do dashboard
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetDashboardStats')
    DROP PROCEDURE sp_GetDashboardStats;
GO

CREATE PROCEDURE sp_GetDashboardStats
    @AreaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        (SELECT COUNT(*) FROM Inqueritos WHERE (@AreaId IS NULL OR AreaId = @AreaId)) AS TotalInqueritos,
        (SELECT COUNT(*) FROM Inqueritos 
         WHERE Ativo = 1 
         AND DataInicio <= GETUTCDATE() 
         AND DataFim >= GETUTCDATE()
         AND (@AreaId IS NULL OR AreaId = @AreaId)) AS InqueritosAtivos,
        (SELECT COUNT(*) FROM RespostasInquerito r 
         INNER JOIN Inqueritos i ON r.InqueritoId = i.Id
         WHERE (@AreaId IS NULL OR i.AreaId = @AreaId)) AS TotalRespostas,
        (SELECT COUNT(*) FROM Questoes q 
         INNER JOIN Inqueritos i ON q.InqueritoId = i.Id
         WHERE (@AreaId IS NULL OR i.AreaId = @AreaId)) AS TotalQuestoes,
        (SELECT COUNT(*) FROM FichasFisicas f 
         INNER JOIN Inqueritos i ON f.InqueritoId = i.Id
         WHERE (@AreaId IS NULL OR i.AreaId = @AreaId)) AS TotalFichasFisicas,
        (SELECT COUNT(*) FROM FichasFisicas f 
         INNER JOIN Inqueritos i ON f.InqueritoId = i.Id
         WHERE f.Preenchida = 1 
         AND (@AreaId IS NULL OR i.AreaId = @AreaId)) AS FichasPreenchidas;
END
GO

-- Procedure para obter resultados de um inquérito
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetResultadosInquerito')
    DROP PROCEDURE sp_GetResultadosInquerito;
GO

CREATE PROCEDURE sp_GetResultadosInquerito
    @InqueritoId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        q.Id AS QuestaoId,
        q.Texto AS QuestaoTexto,
        q.TipoPergunta,
        COUNT(rd.Id) AS TotalRespostas
    FROM Questoes q
    LEFT JOIN RespostasDetalhe rd ON q.Id = rd.QuestaoId
    WHERE q.InqueritoId = @InqueritoId
    GROUP BY q.Id, q.Texto, q.TipoPergunta, q.Ordem
    ORDER BY q.Ordem;
END
GO

-- =============================================
-- VIEWS ÚTEIS
-- =============================================

-- View para listar inquéritos com informações resumidas
IF EXISTS (SELECT * FROM sys.views WHERE name = 'vw_InqueritosResumo')
    DROP VIEW vw_InqueritosResumo;
GO

CREATE VIEW vw_InqueritosResumo AS
SELECT 
    i.Id,
    i.Titulo,
    i.Descricao,
    i.DataInicio,
    i.DataFim,
    i.TokenPublico,
    i.Ativo,
    a.Nome AS AreaNome,
    u.Nome AS CriadoPorNome,
    (SELECT COUNT(*) FROM Questoes WHERE InqueritoId = i.Id) AS TotalQuestoes,
    (SELECT COUNT(*) FROM RespostasInquerito WHERE InqueritoId = i.Id) AS TotalRespostas,
    CASE 
        WHEN i.Ativo = 1 AND i.DataInicio <= GETUTCDATE() AND i.DataFim >= GETUTCDATE() THEN 1 
        ELSE 0 
    END AS EstaAtivo
FROM Inqueritos i
INNER JOIN Areas a ON i.AreaId = a.Id
INNER JOIN Usuarios u ON i.CreatedBy = u.Id;
GO

-- View para estatísticas por área
IF EXISTS (SELECT * FROM sys.views WHERE name = 'vw_EstatisticasPorArea')
    DROP VIEW vw_EstatisticasPorArea;
GO

CREATE VIEW vw_EstatisticasPorArea AS
SELECT 
    a.Id AS AreaId,
    a.Nome AS AreaNome,
    a.Codigo AS AreaCodigo,
    (SELECT COUNT(*) FROM Inqueritos WHERE AreaId = a.Id) AS TotalInqueritos,
    (SELECT COUNT(*) FROM Inqueritos WHERE AreaId = a.Id AND Ativo = 1) AS InqueritosAtivos,
    (SELECT COUNT(*) FROM Usuarios WHERE AreaId = a.Id AND Ativo = 1) AS TotalUsuarios,
    (SELECT COUNT(*) FROM FichasFisicas f 
     INNER JOIN Inqueritos i ON f.InqueritoId = i.Id 
     WHERE i.AreaId = a.Id) AS TotalFichas
FROM Areas a
WHERE a.Ativa = 1;
GO

PRINT 'Base de dados RNTSurvey_Plataforma criada com sucesso!';
PRINT 'Tabelas criadas: Areas, Usuarios, Inqueritos, Questoes, OpcoesResposta, ConfiguracoesGrafico, FichasFisicas, RespostasInquerito, RespostasDetalhe';
PRINT 'Stored Procedures criadas: sp_GetDashboardStats, sp_GetResultadosInquerito';
PRINT 'Views criadas: vw_InqueritosResumo, vw_EstatisticasPorArea';
GO

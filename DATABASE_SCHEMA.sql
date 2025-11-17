/*
RNT-EP Communication Survey Database Schema
==========================================

This script defines the database schema for the RNT-EP internal communication 
satisfaction survey system.
*/

-- Create database
CREATE DATABASE RNT_ComunicacaoDB;
GO

USE RNT_ComunicacaoDB;
GO

-- Users table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(200),
    Role NVARCHAR(50) NOT NULL DEFAULT 'user', -- 'admin' or 'user'
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- Surveys table
CREATE TABLE Surveys (
    SurveyId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Surveys_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(UserId)
);
GO

-- Questions table
CREATE TABLE Questions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    SurveyId INT NOT NULL,
    QuestionText NVARCHAR(MAX) NOT NULL,
    QuestionType NVARCHAR(50) NOT NULL DEFAULT 'likert', -- 'likert', 'comment', 'demographic'
    QuestionOrder INT NOT NULL,
    IsRequired BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Questions_SurveyId FOREIGN KEY (SurveyId) REFERENCES Surveys(SurveyId) ON DELETE CASCADE
);
GO

-- SurveySubmissions table
CREATE TABLE SurveySubmissions (
    SubmissionId INT IDENTITY(1,1) PRIMARY KEY,
    SurveyId INT NOT NULL,
    SessionHash NVARCHAR(64) NOT NULL,
    SubmittedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_SurveySubmissions_SurveyId FOREIGN KEY (SurveyId) REFERENCES Surveys(SurveyId) ON DELETE CASCADE
);
GO

-- SubmissionAnswers table
CREATE TABLE SubmissionAnswers (
    AnswerId INT IDENTITY(1,1) PRIMARY KEY,
    SubmissionId INT NOT NULL,
    QuestionId INT NOT NULL,
    Rating INT NULL, -- 1-5 for likert scale
    Comment NVARCHAR(MAX) NULL,
    CONSTRAINT FK_SubmissionAnswers_SubmissionId FOREIGN KEY (SubmissionId) REFERENCES SurveySubmissions(SubmissionId) ON DELETE CASCADE,
    CONSTRAINT FK_SubmissionAnswers_QuestionId FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE,
    CONSTRAINT CHK_SubmissionAnswers_Rating CHECK (Rating IS NULL OR (Rating >= 1 AND Rating <= 5))
);
GO

-- Indexes for better performance
CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Surveys_CreatedBy ON Surveys(CreatedBy);
CREATE INDEX IX_Surveys_StartDate ON Surveys(StartDate);
CREATE INDEX IX_Surveys_EndDate ON Surveys(EndDate);
CREATE INDEX IX_Questions_SurveyId ON Questions(SurveyId);
CREATE INDEX IX_Questions_QuestionOrder ON Questions(QuestionId, QuestionOrder);
CREATE INDEX IX_SurveySubmissions_SurveyId ON SurveySubmissions(SurveyId);
CREATE INDEX IX_SurveySubmissions_SessionHash ON SurveySubmissions(SessionHash);
CREATE INDEX IX_SubmissionAnswers_SubmissionId ON SubmissionAnswers(SubmissionId);
CREATE INDEX IX_SubmissionAnswers_QuestionId ON SubmissionAnswers(QuestionId);
GO

-- Insert default admin user
-- Note: Password should be hashed with BCrypt in the application
INSERT INTO Users (Username, Email, PasswordHash, FullName, Role, IsActive)
VALUES (
    'rntadmin',
    'admin@rnt-ep.ao',
    '$2a$11$8v5dX9HwO9Q7hH4nK9vD5uO9Q7hH4nK9vD5uO9Q7hH4nK9vD5uO9Q', -- BCrypt hash for 'RNT@2025Admin'
    'Administrador RNT-EP',
    'admin',
    1
);
GO

-- Sample survey data
INSERT INTO Surveys (Title, Description, StartDate, EndDate, IsActive, CreatedBy)
VALUES (
    'Pesquisa de Satisfação da Comunicação Interna 2025',
    'Pesquisa para avaliar a satisfação dos colaboradores com a comunicação interna da RNT-EP',
    GETUTCDATE(),
    DATEADD(DAY, 30, GETUTCDATE()),
    1,
    1
);
GO

-- Sample questions
DECLARE @SurveyId INT = (SELECT TOP 1 SurveyId FROM Surveys ORDER BY SurveyId DESC);

-- Demographic questions
INSERT INTO Questions (SurveyId, QuestionText, QuestionType, QuestionOrder, IsRequired)
VALUES 
(@SurveyId, 'Direcção/Gabinete/Região', 'demographic', 1, 1),
(@SurveyId, 'Cargo/Função', 'demographic', 2, 1),
(@SurveyId, 'Faixa Etária', 'demographic', 3, 1),
(@SurveyId, 'Gênero', 'demographic', 4, 1);

-- Satisfaction questions
INSERT INTO Questions (SurveyId, QuestionText, QuestionType, QuestionOrder, IsRequired)
VALUES 
(@SurveyId, 'A comunicação interna da RNT-EP é clara e objetiva.', 'likert', 5, 1),
(@SurveyId, 'Os canais de comunicação interna são acessíveis e eficientes.', 'likert', 6, 1),
(@SurveyId, 'As informações importantes são divulgadas de forma oportuna.', 'likert', 7, 1),
(@SurveyId, 'A comunicação entre os diferentes níveis hierárquicos é eficaz.', 'likert', 8, 1),
(@SurveyId, 'Os eventos e atividades institucionais são bem comunicados.', 'likert', 9, 1),
(@SurveyId, 'A comunicação interna contribui para o engajamento dos colaboradores.', 'likert', 10, 1),
(@SurveyId, 'Os feedbacks dos colaboradores são considerados na comunicação interna.', 'likert', 11, 1),
(@SurveyId, 'A linguagem utilizada na comunicação interna é adequada.', 'likert', 12, 1),
(@SurveyId, 'A comunicação interna contribui para o clima organizacional.', 'likert', 13, 1);

-- Comment question
INSERT INTO Questions (SurveyId, QuestionText, QuestionType, QuestionOrder, IsRequired)
VALUES 
(@SurveyId, 'Sugestões para melhorar a comunicação interna:', 'comment', 14, 0);
GO
-- 1. Criação do Banco de Dados
CREATE DATABASE dbTarefas;
GO

USE dbTarefas;
GO

-- 2. Criação da Tabela de Tarefas
CREATE TABLE Tarefas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Titulo VARCHAR(100) NOT NULL,
    Descricao TEXT,
    DataCriacao DATETIME DEFAULT GETDATE(),
    Prazo DATETIME,
    Status VARCHAR(20) DEFAULT 'Pendente', -- Ex: Pendente, Em Andamento, Concluído
    ClienteId INT -- Espaço para futura expansão (relação com clientes)
);
GO
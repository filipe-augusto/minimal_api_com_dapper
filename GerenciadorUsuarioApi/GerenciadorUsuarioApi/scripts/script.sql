-- Criação do Schema
CREATE SCHEMA apidb;

-- Criação da tabela de Perfis
CREATE TABLE apidb.Perfis (
    PerfilId SERIAL PRIMARY KEY,
    NomePerfil VARCHAR(100) NOT NULL
);

-- Criação da tabela de Usuários
CREATE TABLE apidb.Usuarios (
    UsuarioId SERIAL PRIMARY KEY,
    NomeUsuario VARCHAR(255) NOT NULL UNIQUE,
    HashSenha VARCHAR(255) NOT NULL,
    PerfilId INT NOT NULL,
    CONSTRAINT fk_perfil FOREIGN KEY (PerfilId) REFERENCES apidb.Perfis(PerfilId)
);

-- Criação da tabela de LogEntries para o Serilog
CREATE TABLE apidb.LogEntries (
    Id SERIAL PRIMARY KEY,
    Message TEXT NOT NULL,
    MessageTemplate TEXT,
    Level VARCHAR(128),
    TimeStamp TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    Exception TEXT,
    Properties JSONB,
    LogEvent JSONB
);
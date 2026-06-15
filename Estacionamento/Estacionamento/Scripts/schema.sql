CREATE DATABASE EstacionamentoDB;
GO

USE EstacionamentoDB;
GO

CREATE TABLE Veiculos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL UNIQUE,
    Modelo VARCHAR(100) NOT NULL,
    Cor VARCHAR(50) NOT NULL,
    TipoVeiculo INT NOT NULL,
    CriadoEm DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    VeiculoId INT NOT NULL,
    Vaga VARCHAR(10) NOT NULL,
    HoraEntrada DATETIME NOT NULL,
    HoraSaida DATETIME NULL,
    ValorTotal DECIMAL(10,2) NULL,
    Status INT NOT NULL DEFAULT 0,
    CriadoEm DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (VeiculoId) REFERENCES Veiculos(Id)
);
GO

CREATE TABLE Pagamentos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TicketId INT NOT NULL,
    Valor DECIMAL(10,2) NOT NULL,
    TipoPagamento INT NOT NULL,
    DataHora DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Pagamentos_Tickets FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
);
GO

CREATE INDEX IX_Veiculos_Placa ON Veiculos(Placa);
CREATE INDEX IX_Tickets_VeiculoId ON Tickets(VeiculoId);
CREATE INDEX IX_Tickets_Status ON Tickets(Status);
GO

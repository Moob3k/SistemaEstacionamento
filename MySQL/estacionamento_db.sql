CREATE DATABASE if not exists estacinamento_db;

CREATE TABLE veiculos (
Id INT PRIMARY KEY auto_increment,
Placa VARCHAR(10) NOT NULL UNIQUE,
Modelo VARCHAR(50),
Cor VARCHAR(30)
);

CREATE TABLE vagas (
Id INT PRIMARY KEY AUTO_INCREMENT,
Codigo VARCHAR(10) NOT NULL UNIQUE,
Situacao VARCHAR(20) NOT NULL DEFAULT 'Disponível',
VeiculoId INT NULL,
FOREIGN KEY (VeiculoId) REFERENCES veiculos(Id)
);

INSERT INTO vagas (Codigo) VALUES
('A1'),
('A2'),
('B1'),
('B2'),
('C1'),
('C2');

SELECT * FROM vagas;


CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `Concursos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Numero` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Descricao` longtext CHARACTER SET utf8mb4 NOT NULL,
    `DataSorteio` datetime(6) NOT NULL,
    `PremioEstimado` decimal(18,2) NOT NULL,
    `Status` longtext CHARACTER SET utf8mb4 NOT NULL,
    `NumerosSorteados` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Concursos` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Apostas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ConcursoId` int NOT NULL,
    `NomeCliente` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Numeros` longtext CHARACTER SET utf8mb4 NOT NULL,
    `DataRegistro` datetime(6) NOT NULL,
    CONSTRAINT `PK_Apostas` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Apostas_Concursos_ConcursoId` FOREIGN KEY (`ConcursoId`) REFERENCES `Concursos` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Apostas_ConcursoId` ON `Apostas` (`ConcursoId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261228234456_InitialCreate', '8.0.13');

COMMIT;


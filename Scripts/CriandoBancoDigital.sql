CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `clientes` (
    `id_cliente` int NOT NULL AUTO_INCREMENT,
    `nome` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `cpf` char(11) CHARACTER SET utf8mb4 NOT NULL,
    `endereco` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `data_nascimento` date NOT NULL,
    CONSTRAINT `PK_clientes` PRIMARY KEY (`id_cliente`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `contas` (
    `id_conta` int NOT NULL AUTO_INCREMENT,
    `id_cliente` int NOT NULL,
    `saldo` decimal(15,2) NOT NULL DEFAULT 0.0,
    `data_abertura` date NOT NULL,
    `tipo_conta` enum('CORRENTE','POUPANCA','EMPRESARIAL') CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_contas` PRIMARY KEY (`id_conta`),
    CONSTRAINT `chk_contas_saldo` CHECK (saldo >= 0),
    CONSTRAINT `FK_contas_clientes_id_cliente` FOREIGN KEY (`id_cliente`) REFERENCES `clientes` (`id_cliente`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `emprestimos` (
    `id_emprestimo` int NOT NULL AUTO_INCREMENT,
    `id_cliente` int NOT NULL,
    `valor_solicitado` decimal(15,2) NOT NULL,
    `taxa_juros_mensal` decimal(6,3) NOT NULL,
    `quantidade_parcelas` smallint unsigned NOT NULL,
    `data_solicitacao` date NOT NULL,
    `status_emprestimo` enum('SOLICITADO','APROVADO','REJEITADO','QUITADO') CHARACTER SET utf8mb4 NOT NULL DEFAULT 'SOLICITADO',
    CONSTRAINT `PK_emprestimos` PRIMARY KEY (`id_emprestimo`),
    CONSTRAINT `chk_emprestimos_juros` CHECK (taxa_juros_mensal >= 0),
    CONSTRAINT `chk_emprestimos_parcelas` CHECK (quantidade_parcelas > 0),
    CONSTRAINT `chk_emprestimos_valor` CHECK (valor_solicitado > 0),
    CONSTRAINT `FK_emprestimos_clientes_id_cliente` FOREIGN KEY (`id_cliente`) REFERENCES `clientes` (`id_cliente`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `cartoes` (
    `id_cartao` int NOT NULL AUTO_INCREMENT,
    `id_conta` int NOT NULL,
    `numero` char(16) CHARACTER SET utf8mb4 NOT NULL,
    `via` smallint unsigned NOT NULL DEFAULT 1,
    `status_cartao` enum('ATIVO','BLOQUEADO','CANCELADO') CHARACTER SET utf8mb4 NOT NULL DEFAULT 'ATIVO',
    `limite` decimal(15,2) NOT NULL DEFAULT 0.0,
    CONSTRAINT `PK_cartoes` PRIMARY KEY (`id_cartao`),
    CONSTRAINT `chk_cartoes_limite` CHECK (limite >= 0),
    CONSTRAINT `chk_cartoes_via` CHECK (via > 0),
    CONSTRAINT `FK_cartoes_contas_id_conta` FOREIGN KEY (`id_conta`) REFERENCES `contas` (`id_conta`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `transacoes` (
    `id_transacao` int NOT NULL AUTO_INCREMENT,
    `id_conta` int NOT NULL,
    `tipo_transacao` enum('DEPOSITO','SAQUE','TRANSFERENCIA') CHARACTER SET utf8mb4 NOT NULL,
    `valor` decimal(15,2) NOT NULL,
    `data_transacao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `descricao` varchar(255) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_transacoes` PRIMARY KEY (`id_transacao`),
    CONSTRAINT `chk_transacoes_valor` CHECK (valor > 0),
    CONSTRAINT `FK_transacoes_contas_id_conta` FOREIGN KEY (`id_conta`) REFERENCES `contas` (`id_conta`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_cartoes_id_conta` ON `cartoes` (`id_conta`);

CREATE UNIQUE INDEX `IX_cartoes_numero` ON `cartoes` (`numero`);

CREATE UNIQUE INDEX `IX_clientes_cpf` ON `clientes` (`cpf`);

CREATE INDEX `IX_contas_id_cliente` ON `contas` (`id_cliente`);

CREATE INDEX `IX_emprestimos_id_cliente` ON `emprestimos` (`id_cliente`);

CREATE INDEX `IX_transacoes_id_conta` ON `transacoes` (`id_conta`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261204170636_CriandoBancoDigital', '9.0.0');

COMMIT;


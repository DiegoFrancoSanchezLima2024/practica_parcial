-- Script de base de datos para la Pasarela de Pagos Distribuida
-- Puedes importar este archivo directamente en phpMyAdmin (servidor XAMPP)

SET FOREIGN_KEY_CHECKS = 0;

-- -------------------------------------------------------------
-- 1. BASE DE DATOS: bnb_db (Banco Nacional de Bolivia)
-- -------------------------------------------------------------
CREATE DATABASE IF NOT EXISTS `bnb_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `bnb_db`;

DROP TABLE IF EXISTS `cuentas`;
CREATE TABLE `cuentas` (
  `cuenta` VARCHAR(20) NOT NULL,
  `ci` VARCHAR(20) NOT NULL,
  `nombres` VARCHAR(50) NOT NULL,
  `apellidos` VARCHAR(50) NOT NULL,
  `saldo` DECIMAL(15,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`cuenta`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Cuentas de BNB (comienzan con "1")
INSERT INTO `cuentas` (`cuenta`, `ci`, `nombres`, `apellidos`, `saldo`) VALUES
('101-1111', '1234567', 'Diego', 'Perez', 5000.00),
('101-2222', '7654321', 'Maria', 'Gomez', 1500.50),
('101-3333', '9876543', 'Comercio BNB', 'Central', 100000.00);


-- -------------------------------------------------------------
-- 2. BASE DE DATOS: banco_economico_db (Banco Económico)
-- -------------------------------------------------------------
CREATE DATABASE IF NOT EXISTS `banco_economico_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `banco_economico_db`;

DROP TABLE IF EXISTS `cuentas`;
CREATE TABLE `cuentas` (
  `cuenta` VARCHAR(20) NOT NULL,
  `ci` VARCHAR(20) NOT NULL,
  `nombres` VARCHAR(50) NOT NULL,
  `apellidos` VARCHAR(50) NOT NULL,
  `saldo` DECIMAL(15,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`cuenta`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

DROP TABLE IF EXISTS `movimientos`;
CREATE TABLE `movimientos` (
  `id` INT AUTO_INCREMENT NOT NULL,
  `cuenta` VARCHAR(20) NOT NULL,
  `fecha` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `monto` DECIMAL(15,2) NOT NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`cuenta`) REFERENCES `cuentas` (`cuenta`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Cuentas de Banco Económico (comienzan con "2")
INSERT INTO `cuentas` (`cuenta`, `ci`, `nombres`, `apellidos`, `saldo`) VALUES
('201-1111', '4567890', 'Juan', 'Choque', 350.00),
('201-2222', '3210987', 'Ana', 'Ramos', 2200.00),
('201-3333', '8765432', 'Comercio Economico', 'S.A.', 150000.00);

-- Movimientos iniciales
INSERT INTO `movimientos` (`cuenta`, `fecha`, `monto`) VALUES
('201-1111', NOW(), 350.00),
('201-2222', NOW(), 2200.00),
('201-3333', NOW(), 150000.00);


-- -------------------------------------------------------------
-- 3. BASE DE DATOS: intermediador_db (Pasarela Laravel)
-- -------------------------------------------------------------
CREATE DATABASE IF NOT EXISTS `intermediador_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `intermediador_db`;

DROP TABLE IF EXISTS `users`;
CREATE TABLE `users` (
  `id` BIGINT AUTO_INCREMENT NOT NULL,
  `name` VARCHAR(255) NOT NULL,
  `email` VARCHAR(255) NOT NULL,
  `password` VARCHAR(255) NOT NULL,
  `created_at` TIMESTAMP NULL DEFAULT NULL,
  `updated_at` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

DROP TABLE IF EXISTS `transacciones`;
CREATE TABLE `transacciones` (
  `id` BIGINT AUTO_INCREMENT NOT NULL,
  `fecha` DATETIME NOT NULL,
  `cuenta_origen` VARCHAR(20) NOT NULL,
  `cuenta_destino` VARCHAR(20) NOT NULL,
  `monto` DECIMAL(15,2) NOT NULL,
  `resultado` VARCHAR(50) NOT NULL, -- 'EXITOSO' o 'FALLIDO'
  `detalles` VARCHAR(255) DEFAULT NULL,
  `created_at` TIMESTAMP NULL DEFAULT NULL,
  `updated_at` TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Insertar un comercio para iniciar sesión en la pasarela
-- La contraseña en hash bcrypt es: 'password' (para $2y$12$lOsnKx5r9hJ1C3l65V9n..gK9/9i7g3216tZ7.sYv2p4z.e3y/gOm)
-- O podemos usar 'comercio@pasarela.com' con contraseña cifrada
INSERT INTO `users` (`id`, `name`, `email`, `password`, `created_at`, `updated_at`) VALUES
(1, 'Comercio Afiliado 1', 'comercio@pasarela.com', '$2y$12$7kP.Lg6cKzH2uQW/1E23Re9Zf1E6iA0Ym/f.m3o11w4B3/W.2JvO.', NOW(), NOW());

SET FOREIGN_KEY_CHECKS = 1;

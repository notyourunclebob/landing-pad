-- Adminer 5.4.1 MySQL 8.0.19 dump

SET NAMES utf8;
SET time_zone = '+00:00';
SET foreign_key_checks = 0;
SET sql_mode = 'NO_AUTO_VALUE_ON_ZERO';

SET NAMES utf8mb4;

DROP TABLE IF EXISTS `tblCategory`;
CREATE TABLE `tblCategory` (
  `id` int NOT NULL AUTO_INCREMENT,
  `category` varchar(50) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `tblCategory` (`id`, `category`) VALUES
(1,	'Tehcnology'),
(2,	'School'),
(3,	'Play'),
(4,	'Data');

DROP TABLE IF EXISTS `tblLinks`;
CREATE TABLE `tblLinks` (
  `id` int NOT NULL AUTO_INCREMENT,
  `permalink` varchar(200) NOT NULL,
  `categoryId` varchar(50) NOT NULL,
  `pinned` tinyint NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;


-- 2025-12-01 21:43:17 UTC
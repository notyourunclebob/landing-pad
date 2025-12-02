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
CREATE TABLE `tblPermalinks` (
  `id` int NOT NULL AUTO_INCREMENT,
  `permalink` varchar(200) NOT NULL,
  `categoryId` int NOT NULL,
  `pinned` tinyint NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `tblLinks` (`id`, `permalink`, `categoryId`, `pinned`) VALUES
(1,	'https://www.nscc.ca/',	'2',	0),
(2,	'http://linkedin.com/',	'4',	0),
(3,	'https://nscconline.brightspace.com/',	'2',	0),
(4,	'https://www.linkedin.com/learning/',	'2',	0),
(5,	'https://www.awsacademy.com/vforcesite/LMS_Login',	'2',	0),
(6,	'https://en.nextjs.im/docs',	'1',	0),
(7,	'https://learn.microsoft.com/en-us/',	'1',	0),
(8,	'https://git-scm.com/docs',	'1',	0),
(9,	'https://github.com/',	'4',	0),
(10,	'https://developer.gimp.org/',	'1',	0),
(11,	'https://mesonbuild.com/',	'1',	0),
(12,	'https://docs.docker.com/',	'1',	0),
(13,	'https://quicktype.io/',	'1',	0),
(14,	'https://tailwindcss.com/',	'1',	0),
(15,	'https://getbootstrap.com/',	'1',	0),
(16,	'https://www.giantbomb.com/',	'3',	0),
(17,	'https://gamersnexus.net/',	'3',	0),
(18,	'https://level1techs.com/',	'3',	0),
(19,	'https://www.gog.com/en/',	'3',	0),
(20,	'https://www.youtube.com/',	'3',	0),
(21,	'https://www.twitch.tv/',	'3',	0),
(22,	'https://www.404media.co/',	'3',	0),
(23,	'https://aftermath.site/',	'3',	0),
(24,	'https://coolors.co/',	'1',	0),
(25,	'https://www.coolzonemedia.com/',	'3',	0),
(26,	'https://www.iheart.com/',	'3',	0),
(27,	'https://watch.dropout.tv/',	'3',	0),
(28,	'https://www.reddit.com/',	'4',	0),
(29,	'https://discord.com/',	'4',	0);

-- 2025-12-02 19:08:28 UTC
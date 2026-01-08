CREATE TABLE IF NOT EXISTS `users` (
  `Id` BIGINT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(100) NOT NULL,
  `Email` VARCHAR(200) NULL,
  `CreatedAt` DATETIME NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `users` (`UserName`, `Email`, `CreatedAt`) VALUES
  ('NeoFlux', 'neo.flux@example.com', '2024-01-12 09:30:00'),
  ('CipherBloom', 'cipher.bloom@example.com', '2024-02-03 14:45:00'),
  ('VantaRogue', NULL, '2024-02-20 18:20:00'),
  ('ArcadiaPulse', 'arcadia.pulse@example.com', '2024-03-05 11:10:00'),
  ('NovaByte', 'nova.byte@example.com', '2024-03-18 22:05:00');

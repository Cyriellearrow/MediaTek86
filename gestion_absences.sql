-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Hôte : 127.0.0.1:3306
-- Généré le : jeu. 17 déc. 2026
-- Version du serveur : 8.4.7
-- Version de PHP : 8.3.28

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de données : `gestion_absences`
--
CREATE DATABASE IF NOT EXISTS `gestion_absences` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER IF NOT EXISTS 'user_absences'@'localhost' IDENTIFIED BY 'MotDePasseApp2026';
GRANT USAGE ON *.* TO 'user_absences'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON `gestion_absences`.* TO 'user_absences'@'localhost';
USE `gestion_absences`;

SET FOREIGN_KEY_CHECKS = 0;

-- --------------------------------------------------------

--
-- Structure de la table `absence`
--

DROP TABLE IF EXISTS `absence`;
CREATE TABLE IF NOT EXISTS `absence` (
  `idpersonnel` int NOT NULL,
  `datedebut` datetime NOT NULL,
  `datefin` datetime NOT NULL,
  `idmotif` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE utf8mb4_unicode_ci;

--
-- Déchargement des données de la table `absence`
--

INSERT INTO `absence` (`idpersonnel`, `datedebut`, `datefin`, `idmotif`) VALUES
(1, '2025-02-04 00:00:00', '2025-02-06 00:00:00', 3),
(1, '2025-07-08 00:00:00', '2025-07-19 00:00:00', 1),
(1, '2025-11-04 00:00:00', '2025-11-05 00:00:00', 2),
(1, '2026-04-07 00:00:00', '2026-04-11 00:00:00', 4),
(1, '2026-08-04 00:00:00', '2026-08-17 00:00:00', 1),
(2, '2025-02-05 00:00:00', '2025-02-07 00:00:00', 3),
(2, '2025-07-09 00:00:00', '2025-07-20 00:00:00', 1),
(2, '2025-11-05 00:00:00', '2025-11-06 00:00:00', 2),
(2, '2026-04-08 00:00:00', '2026-04-12 00:00:00', 4),
(2, '2026-08-05 00:00:00', '2026-08-18 00:00:00', 1),
(3, '2025-02-06 00:00:00', '2025-02-08 00:00:00', 3),
(3, '2025-07-10 00:00:00', '2025-07-21 00:00:00', 1),
(3, '2025-11-06 00:00:00', '2025-11-07 00:00:00', 2),
(3, '2026-04-09 00:00:00', '2026-04-13 00:00:00', 4),
(3, '2026-08-06 00:00:00', '2026-08-19 00:00:00', 1),
(4, '2025-02-07 00:00:00', '2025-02-09 00:00:00', 3),
(4, '2025-07-11 00:00:00', '2025-07-22 00:00:00', 1),
(4, '2025-11-07 00:00:00', '2025-11-08 00:00:00', 2),
(4, '2026-04-10 00:00:00', '2026-04-14 00:00:00', 4),
(4, '2026-08-07 00:00:00', '2026-08-20 00:00:00', 1),
(5, '2025-02-08 00:00:00', '2025-02-10 00:00:00', 3),
(5, '2025-07-12 00:00:00', '2025-07-23 00:00:00', 1),
(5, '2025-11-08 00:00:00', '2025-11-09 00:00:00', 2),
(5, '2026-04-11 00:00:00', '2026-04-15 00:00:00', 4),
(5, '2026-08-08 00:00:00', '2026-08-21 00:00:00', 1),
(6, '2025-02-09 00:00:00', '2025-02-11 00:00:00', 3),
(6, '2025-07-13 00:00:00', '2025-07-24 00:00:00', 1),
(6, '2025-11-09 00:00:00', '2025-11-10 00:00:00', 2),
(6, '2026-04-12 00:00:00', '2026-04-16 00:00:00', 4),
(6, '2026-08-09 00:00:00', '2026-08-22 00:00:00', 1),
(7, '2025-02-10 00:00:00', '2025-02-12 00:00:00', 3),
(7, '2025-07-14 00:00:00', '2025-07-25 00:00:00', 1),
(7, '2025-11-10 00:00:00', '2025-11-11 00:00:00', 2),
(7, '2026-04-13 00:00:00', '2026-04-17 00:00:00', 4),
(7, '2026-08-10 00:00:00', '2026-08-23 00:00:00', 1),
(8, '2025-02-11 00:00:00', '2025-02-13 00:00:00', 3),
(8, '2025-07-15 00:00:00', '2025-07-26 00:00:00', 1),
(8, '2025-11-11 00:00:00', '2025-11-12 00:00:00', 2),
(8, '2026-04-14 00:00:00', '2026-04-18 00:00:00', 4),
(8, '2026-08-11 00:00:00', '2026-08-24 00:00:00', 1),
(9, '2025-02-12 00:00:00', '2025-02-14 00:00:00', 3),
(9, '2025-07-16 00:00:00', '2025-07-27 00:00:00', 1),
(9, '2025-11-12 00:00:00', '2025-11-13 00:00:00', 2),
(9, '2026-04-15 00:00:00', '2026-04-19 00:00:00', 4),
(9, '2026-08-12 00:00:00', '2026-08-25 00:00:00', 1),
(10, '2025-02-13 00:00:00', '2025-02-15 00:00:00', 3),
(10, '2025-07-17 00:00:00', '2025-07-28 00:00:00', 1),
(10, '2025-11-13 00:00:00', '2025-11-14 00:00:00', 2),
(10, '2026-04-16 00:00:00', '2026-04-20 00:00:00', 4),
(10, '2026-08-13 00:00:00', '2026-08-26 00:00:00', 1);

-- --------------------------------------------------------

--
-- Structure de la table `motif`
--

DROP TABLE IF EXISTS `motif`;
CREATE TABLE IF NOT EXISTS `motif` (
  `idmotif` int NOT NULL,
  `libelle` varchar(128) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE utf8mb4_unicode_ci;

--
-- Déchargement des données de la table `motif`
--

INSERT INTO `motif` (`idmotif`, `libelle`) VALUES
(1, 'vacances'),
(2, 'maladie'),
(3, 'motif familial'),
(4, 'congé parental');

-- --------------------------------------------------------

--
-- Structure de la table `personnel`
--

DROP TABLE IF EXISTS `personnel`;
CREATE TABLE IF NOT EXISTS `personnel` (
  `idpersonnel` int NOT NULL,
  `nom` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `prenom` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tel` varchar(15) COLLATE utf8mb4_unicode_ci NOT NULL,
  `mail` varchar(128) COLLATE utf8mb4_unicode_ci NOT NULL,
  `idservice` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE utf8mb4_unicode_ci;

--
-- Déchargement des données de la table `personnel`
--

INSERT INTO `personnel` (`idpersonnel`, `nom`, `prenom`, `tel`, `mail`, `idservice`) VALUES
(1, 'Martin', 'Julie', '0600000001', 'julie.martin@mediatek86.fr', 1),
(2, 'Bernard', 'Lucas', '0600000002', 'lucas.bernard@mediatek86.fr', 2),
(3, 'Dubois', 'Emma', '0600000003', 'emma.dubois@mediatek86.fr', 3),
(4, 'Petit', 'Hugo', '0600000004', 'hugo.petit@mediatek86.fr', 1),
(5, 'Robert', 'Chloé', '0600000005', 'chloe.robert@mediatek86.fr', 2),
(6, 'Richard', 'Nathan', '0600000006', 'nathan.richard@mediatek86.fr', 3),
(7, 'Durand', 'Léa', '0600000007', 'lea.durand@mediatek86.fr', 1),
(8, 'Leroy', 'Thomas', '0600000008', 'thomas.leroy@mediatek86.fr', 2),
(9, 'Moreau', 'Camille', '0600000009', 'camille.moreau@mediatek86.fr', 3),
(10, 'Simon', 'Antoine', '0600000010', 'antoine.simon@mediatek86.fr', 1);

-- --------------------------------------------------------

--
-- Structure de la table `responsable`
--

DROP TABLE IF EXISTS `responsable`;
CREATE TABLE IF NOT EXISTS `responsable` (
  `login` varchar(64) COLLATE utf8mb4_unicode_ci NOT NULL,
  `pwd` varchar(64) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE utf8mb4_unicode_ci;

--
-- Déchargement des données de la table `responsable`
--

INSERT INTO `responsable` (`login`, `pwd`) VALUES
('admin_rh', '059a50ce956b7ec61527c7ecc0c55b5a009dc54ab4acddce8852b46baa2aba30');

-- --------------------------------------------------------

--
-- Structure de la table `service`
--

DROP TABLE IF EXISTS `service`;
CREATE TABLE IF NOT EXISTS `service` (
  `idservice` int NOT NULL,
  `nom` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE utf8mb4_unicode_ci;

--
-- Déchargement des données de la table `service`
--

INSERT INTO `service` (`idservice`, `nom`) VALUES
(1, 'administratif'),
(2, 'médiation culturelle'),
(3, 'prêt');

--
-- Index pour les tables déchargées
--

--
-- Index pour la table `absence`
--
ALTER TABLE `absence`
  ADD PRIMARY KEY (`idpersonnel`,`datedebut`),
  ADD KEY `idmotif` (`idmotif`);

--
-- Index pour la table `motif`
--
ALTER TABLE `motif`
  ADD PRIMARY KEY (`idmotif`);

--
-- Index pour la table `personnel`
--
ALTER TABLE `personnel`
  ADD PRIMARY KEY (`idpersonnel`),
  ADD KEY `idservice` (`idservice`);

--
-- Index pour la table `responsable`
--
ALTER TABLE `responsable`
  ADD PRIMARY KEY (`login`);

--
-- Index pour la table `service`
--
ALTER TABLE `service`
  ADD PRIMARY KEY (`idservice`);

--
-- AUTO_INCREMENT pour les tables déchargées
--

--
-- AUTO_INCREMENT pour la table `motif`
--
ALTER TABLE `motif`
  MODIFY `idmotif` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT pour la table `personnel`
--
ALTER TABLE `personnel`
  MODIFY `idpersonnel` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT pour la table `service`
--
ALTER TABLE `service`
  MODIFY `idservice` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Contraintes pour les tables déchargées
--

ALTER TABLE `absence`
  ADD CONSTRAINT `absence_ibfk_1` FOREIGN KEY (`idpersonnel`) REFERENCES `personnel` (`idpersonnel`),
  ADD CONSTRAINT `absence_ibfk_2` FOREIGN KEY (`idmotif`) REFERENCES `motif` (`idmotif`);

ALTER TABLE `personnel`
  ADD CONSTRAINT `personnel_ibfk_1` FOREIGN KEY (`idservice`) REFERENCES `service` (`idservice`);

SET FOREIGN_KEY_CHECKS = 1;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
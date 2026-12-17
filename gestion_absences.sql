-- Script complet de la base de données gestion_absences (application MediaTek86)
-- Attention : les tables existantes sont supprimées puis recréées

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS gestion_absences CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE gestion_absences;

-- utilisateur utilisé par l'application (voir Access.cs)
CREATE USER IF NOT EXISTS 'user_absences'@'localhost' IDENTIFIED BY 'MotDePasseApp2026';
GRANT SELECT, INSERT, UPDATE, DELETE ON gestion_absences.* TO 'user_absences'@'localhost';

DROP TABLE IF EXISTS absence;
DROP TABLE IF EXISTS personnel;
DROP TABLE IF EXISTS service;
DROP TABLE IF EXISTS motif;
DROP TABLE IF EXISTS responsable;

CREATE TABLE service (
  idservice INT NOT NULL AUTO_INCREMENT,
  nom VARCHAR(50) NOT NULL,
  PRIMARY KEY (idservice)
) ENGINE=InnoDB;

CREATE TABLE motif (
  idmotif INT NOT NULL AUTO_INCREMENT,
  libelle VARCHAR(128) NOT NULL,
  PRIMARY KEY (idmotif)
) ENGINE=InnoDB;

CREATE TABLE personnel (
  idpersonnel INT NOT NULL AUTO_INCREMENT,
  nom VARCHAR(50) NOT NULL,
  prenom VARCHAR(50) NOT NULL,
  tel VARCHAR(15) NOT NULL,
  mail VARCHAR(128) NOT NULL,
  idservice INT NOT NULL,
  PRIMARY KEY (idpersonnel),
  FOREIGN KEY (idservice) REFERENCES service (idservice)
) ENGINE=InnoDB;

CREATE TABLE absence (
  idpersonnel INT NOT NULL,
  datedebut DATETIME NOT NULL,
  datefin DATETIME NOT NULL,
  idmotif INT NOT NULL,
  PRIMARY KEY (idpersonnel, datedebut),
  FOREIGN KEY (idpersonnel) REFERENCES personnel (idpersonnel),
  FOREIGN KEY (idmotif) REFERENCES motif (idmotif)
) ENGINE=InnoDB;

CREATE TABLE responsable (
  login VARCHAR(64) NOT NULL,
  pwd VARCHAR(64) NOT NULL
) ENGINE=InnoDB;

INSERT INTO responsable (login, pwd) VALUES
('admin_rh', '059a50ce956b7ec61527c7ecc0c55b5a009dc54ab4acddce8852b46baa2aba30');

INSERT INTO service (idservice, nom) VALUES
(1, 'administratif'),
(2, 'médiation culturelle'),
(3, 'prêt');

INSERT INTO motif (idmotif, libelle) VALUES
(1, 'vacances'),
(2, 'maladie'),
(3, 'motif familial'),
(4, 'congé parental');

INSERT INTO personnel (idpersonnel, nom, prenom, tel, mail, idservice) VALUES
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

INSERT INTO absence (idpersonnel, datedebut, datefin, idmotif) VALUES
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

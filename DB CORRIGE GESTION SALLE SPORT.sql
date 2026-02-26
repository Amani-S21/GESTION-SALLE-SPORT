-- Création de la base de données
CREATE DATABASE GESTION_SALLE_SPORT_EXAMEN;
GO

-- Utilisation de la base
USE GESTION_SALLE_SPORT_EXAMEN
GO

-- Table des utilisateurs (Admins, Secrétaires, Coachs)
CREATE TABLE tUtilisateurs (
    Id INT PRIMARY KEY IDENTITY(1,1),
	Matricule as ('AGENT' + RIGHT ('000' + CAST(Id as NVARCHAR(3)), 3)) persisted,
    Nom NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
	NomUtilisateur NVARCHAR(100) unique,
    MotDePasseHash NVARCHAR(255), -- à hasher du côté Application
    Roles NVARCHAR(50) -- Admin, Caissier, Coach
);
GO

-- Table des abonnés
CREATE TABLE tAbonnes (
    Id INT PRIMARY KEY IDENTITY(1,1),
	Code as ('CLIENT' + RIGHT ('000' + CAST(Id as NVARCHAR(3)), 3)) persisted,
    Nom NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(15),
    DateInscription DATE NOT NULL
);
GO

-- Table des abonnements
CREATE TABLE tAbonnements (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdAbonne INT FOREIGN KEY REFERENCES tAbonnes(Id),
    TypeAbonnement NVARCHAR(50) NOT NULL, -- Basic, Standard, Premium
    DateDebut DATE NOT NULL,
    DateFin DATE NOT NULL,
    Montant DECIMAL(10, 2) NOT NULL
)

GO

-- Table des paiements
CREATE TABLE tPaiements (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdAbonne INT FOREIGN KEY REFERENCES tAbonnes(Id),
    DatePaiement DATE,
    Montant DECIMAL(10,2),
	ModePaiement NVARCHAR(50), -- Carte, Espèces, Virement, PayPal, etc.
    Statut NVARCHAR(50) DEFAULT 'En attente' -- Payé, En attente, En retard
);
GO

-- Table des factures
CREATE TABLE tFactures (
    Id INT PRIMARY KEY IDENTITY(1,1),
	IdAbonne int foreign key references tAbonnes(id),
    IdAbonnement INT FOREIGN KEY REFERENCES tAbonnements(Id),
	IdPaiement int foreign key references tPaiements(Id),
    DateEmission DATE NOT NULL,
    Montant DECIMAL(10, 2) NOT NULL
)

GO

-- Table des cours collectifs
CREATE TABLE tCoursCollectifs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Titre NVARCHAR(100),
    Jour NVARCHAR(20),
    Heure TIME,
    Coach NVARCHAR(100)
);
GO

-- Table des inscriptions aux cours
CREATE TABLE tInscriptionsCours (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdAbonne INT,
    IdCours INT,
    DateInscription DATE,
    FOREIGN KEY (IdAbonne) REFERENCES tAbonnes(Id),
    FOREIGN KEY (IdCours) REFERENCES tCoursCollectifs(Id)
);
GO

-- Table de l'historique des actions utilisateurs
CREATE TABLE tHistoriqueActions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdUtilisateur INT,
    Actions NVARCHAR(255),
    DateAction DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (IdUtilisateur) REFERENCES tUtilisateurs(Id)
);
GO

create PROCEDURE SaveUtilisateurs (
    @Id INT,
    @Nom NVARCHAR(100),
    @Email NVARCHAR(100),
	@NomUtilisateur NVARCHAR(100),
    @MotDePasseHash NVARCHAR(255),
    @Roles NVARCHAR(50)
)AS
BEGIN

IF @Id IN (SELECT Id FROM tUtilisateurs)
BEGIN
UPDATE tUtilisateurs SET Nom=@Nom, Email=@Email, NomUtilisateur=@NomUtilisateur, MotDePasseHash=@MotDePasseHash, Roles=@Roles WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tUtilisateurs(Nom,Email,NomUtilisateur,MotDePasseHash,Roles)
VALUES(@Nom,@Email,@NomUtilisateur,@MotDePasseHash,@Roles)
END

END

GO

CREATE PROCEDURE SaveAbonnes (
    @Id INT,
    @Nom NVARCHAR(100),
    @Email NVARCHAR(100),
    @Telephone NVARCHAR(20),
    @DateInscription DATE
)AS
BEGIN

IF @Id IN (SELECT Id FROM tAbonnes)
BEGIN
UPDATE tAbonnes SET Nom=@Nom, Email=@Email, Telephone=@Telephone, DateInscription=@DateInscription WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tAbonnes(Nom,Email,Telephone,DateInscription)
VALUES(@Nom,@Email,@Telephone,@DateInscription)
END

END

GO

create PROCEDURE SaveAbonnements (
    @Id INT,
    @IdAbonne INT,
    @TypeAbonnement NVARCHAR(50),
    @DateDebut DATE,
    @DateFin DATE,
    @Montant DECIMAL(10, 2)
)AS
BEGIN

IF @Id IN (SELECT Id FROM tAbonnements)
BEGIN
UPDATE tAbonnements SET IdAbonne=@IdAbonne, TypeAbonnement=@TypeAbonnement,
DateDebut=@DateDebut, DateFin=@DateFin, Montant=@Montant WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tAbonnements(IdAbonne,TypeAbonnement,DateDebut,DateFin,Montant)
VALUES(@IdAbonne,@TypeAbonnement,@DateDebut,@DateFin,@Montant)
END

END

GO

CREATE PROCEDURE SaveFactures (
    @Id INT,
	@IdAbonne int,
    @IdAbonnement INT,
	@IdPaiement int, 
    @DateEmission DATE,
    @Montant DECIMAL(10, 2)
)AS
BEGIN

IF @Id IN (SELECT Id FROM tFactures)
BEGIN
UPDATE tFactures SET IdAbonne=@IdAbonne,IdAbonnement=@IdAbonnement,IdPaiement=@IdPaiement, DateEmission=@DateEmission, 
Montant=@Montant WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tFactures(IdAbonne,IdAbonnement,DateEmission,Montant)
VALUES(@IdAbonne,@IdAbonnement,@DateEmission,@Montant)
END

END

GO

CREATE PROCEDURE SavePaiements (
    @Id INT,
    @IdAbonne INT,
    @DatePaiement DATE,
    @Montant DECIMAL(10,2),
    @ModePaiement NVARCHAR(50),
    @Statut NVARCHAR(50)
)AS
BEGIN

IF @Id IN (SELECT Id FROM tPaiements)
BEGIN
UPDATE tPaiements SET IdAbonne=@IdAbonne,DatePaiement=@DatePaiement,
Montant=@Montant,ModePaiement=@ModePaiement, Statut=@Statut WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tPaiements(IdAbonne, DatePaiement, Montant, ModePaiement, Statut)
VALUES(@IdAbonne, @DatePaiement, @Montant, @ModePaiement, @Statut)
END

END
GO


CREATE PROCEDURE SaveCoursCollectifs (
    @Id INT,
    @Titre NVARCHAR(100),
    @Jour NVARCHAR(20),
    @Heure TIME,
    @Coach NVARCHAR(100)
)AS
BEGIN

IF @Id IN (SELECT Id FROM tCoursCollectifs)
BEGIN
UPDATE tCoursCollectifs SET Titre=@Titre, Jour=@Jour, Heure=@Heure, Coach=@Coach WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tCoursCollectifs(Titre,Jour,Heure,Coach)
VALUES(@Titre,@Jour,@Heure,@Coach)
END

END
GO


CREATE PROCEDURE SaveInscriptionsCours (
    @Id INT,
    @IdAbonne INT,
    @IdCours INT,
    @DateInscription DATE
)AS
BEGIN

IF @Id IN (SELECT Id FROM tInscriptionsCours)
BEGIN
UPDATE tInscriptionsCours SET IdAbonne=@IdAbonne, IdCours=@IdCours, DateInscription=@DateInscription WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tInscriptionsCours(IdAbonne,IdCours,DateInscription)
VALUES(@IdAbonne,@IdCours,@DateInscription)
END

END
GO


CREATE PROCEDURE SaveHistoriqueActions (
    @Id INT,
    @IdUtilisateur INT,
    @Actions NVARCHAR(255),
    @DateAction DATETIME
)AS
BEGIN

IF @Id IN(SELECT Id FROM tHistoriqueActions)
BEGIN
UPDATE tHistoriqueActions SET IdUtilisateur=@IdUtilisateur, Actions=@Actions, DateAction=@DateAction WHERE Id=@Id
END

ELSE
BEGIN
INSERT INTO tHistoriqueActions(IdUtilisateur,Actions,DateAction)
VALUES(@IdUtilisateur,@Actions,@DateAction)
END

END

GO

alter view AfficheNomAbonnedansAbonnement
as
select abmet.Id,abmet.IdAbonne,abo.Nom NomAbonne,abmet.TypeAbonnement, abmet.DateDebut, abmet.DateFin, abmet.Montant from tAbonnements abmet
inner join tAbonnes abo on abmet.IdAbonne = abo.Id

alter view AfficheNomAbonnedansFacture
as
select fac.Id, fac.IdAbonne, abo.Nom NomAbonne, fac.IdAbonnement, abomt.TypeAbonnement, fac.DateEmission, abomt.DateDebut, abomt.DateFin, fac.Montant
from tFactures fac
inner join tAbonnes abo on fac.IdAbonne = abo.Id
inner join tAbonnements abomt on fac.IdAbonnement = abomt.Id
 
create view AfficheNomAbonnedansInscriptionCours
as
select insCo.Id, insCo.IdAbonne,abo.Nom NomAbonne, insCo.IdCours, cou.Titre TitreCours, insCo.DateInscription 
from tInscriptionsCours insCo
inner join tAbonnes abo on insCo.IdAbonne = abo.Id
inner join tCoursCollectifs cou on insCo.IdCours = cou.Id

create view AfficheNomAbonnedansPaiement
as
select p.Id, p.IdAbonne, abo.Nom NomAbonne, p.DatePaiement, p.Montant, p.ModePaiement, p.Statut  
from tPaiements p
inner join tAbonnes abo on p.IdAbonne = abo.Id

CREATE VIEW AfficheHistoriqueActionsAvecNom
AS
SELECT 
    h.Id,
    h.IdUtilisateur,
    u.Nom AS NomUtilisateur,
    u.Roles,
    h.Actions,
    h.DateAction
FROM 
    tHistoriqueActions h
INNER JOIN 
    tUtilisateurs u ON h.IdUtilisateur = u.Id;

select * from AfficheHistoriqueActionsAvecNom

SELECT * FROM AfficheNomAbonnedansAbonnement;

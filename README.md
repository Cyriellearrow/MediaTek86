# Application MediaTek86
Application C# écrite sous Visual Studio 2026 et exploitant une BDD MySQL.<br><br>
<strong>Important :</strong><br>
Si lors de l'exécution, vous obtenez une erreur d'accès à la BDD de type :<br>
<code>Retrieval of the RSA public key is not enabled for insecure connections.</code><br>
Alors, il faut ajouter le paramètre suivant dans la chaîne de connexion :<br>
<code>AllowPublicKeyRetrieval=True;</code><br>
La chaîne de connexion se trouve dans la classe Access (dossier 'dal').<br>

## Présentation de l'application
### But de l'application
MediaTek86 est un réseau qui gère les médiathèques de la Vienne. Cette application de bureau permet au responsable de <strong>gérer le personnel des médiathèques, leur service d'affectation et leurs absences</strong>.<br>
L'accès à l'application est réservé au responsable, avec un login et un mot de passe.

### Structure de la BDD
La BDD est au format MySQL. Voici le MCD :<br>
![MCD](image/MediaTek86-mcd.jpg)

La BDD contient aussi la table 'responsable' (login, pwd), utilisée pour l'authentification. Le mot de passe est haché en SHA2-256.

### Interface et fonctionnalités
#### Authentification
![Fenêtre d'authentification](image/connection.png)

#### Gestion du personnel
![Fenêtre du personnel](image/fenetre_personnel.png)

#### Gestion des absences
![Fenêtre des absences](image/fenetre_absence.png)

#### Video tutorial
(https://drive.google.com/file/d/1-O6bOOpGlc9SxtFEQbZE7kkdY6OqKyEi/view?usp=sharing).

#### documentation technique au format chm
a trouver dans MediaTek86.Documentation/Help/MediaTek86.Documentation.chm

L'application permet de :<br>
. se connecter avec le compte du responsable ;<br>
. présenter la liste du personnel (nom, prénom, téléphone, mail, service) ;<br>
. ajouter, modifier ou supprimer un personnel (ses absences sont alors aussi supprimées) ;<br>
. présenter les absences d'un personnel, de la plus récente à la plus ancienne ;<br>
. ajouter, modifier ou supprimer une absence.<br>

Contrôles réalisés :<br>
. tous les champs doivent être remplis ;<br>
. la date de fin ne peut pas être antérieure à la date de début ;<br>
. deux absences d'un même personnel ne peuvent pas se chevaucher ;<br>
. une confirmation est demandée avant une modification ou une suppression.

### Organisation du code
L'application est structurée dans le respect du pattern MVC :<br>
. 'view' : les fenêtres ;<br>
. 'controller' : un contrôleur par fenêtre ;<br>
. 'model' : les classes métier ;<br>
. 'dal' : les requêtes SQL demandées par les contrôleurs ;<br>
. 'bddmanager' : la connexion à la BDD et l'exécution des requêtes.

## Étapes de construction
Les commits montrent la création de l'application étape par étape.
### Commit "Ajouter .gitattributes et .gitignore"
Création du dépôt.
### Commit "Ajoutez des fichiers projet."
Ajout du projet Visual Studio.
### Commit "Creatio des Vue personnel, anthentification et Absence"
Dessin des trois fenêtres.
### Commit "1. Se connecter Comparer le login et le mot de passe haché, puis afficher les personnels"
Authentification et affichage de la liste du personnel.
### Commit "Ajout de toutes les fonctionalisté restante et clean des annotations"
Toutes les fonctionnalités sont codées.
### Commit "Mise a jour amélioration et fin des annotations + fixe probleme de déclaration dans les frm+ update de la documentation"
Corrections, commentaires et documentation technique.
### Commit "add image et build installer"
Ajout des images et création de l'installeur.
### Commit "modif fix bug + data base"
Correction de bugs et ajout de la base de données.

## Installation
Il faut d'abord installer les outils suivants :<br>
. un SGBDR MySQL (par exemple en installant WampServer) ;<br>
. Visual Studio, pour manipuler le code.<br>

Il faut ensuite :<br>
. dans MySQL, exécuter le script gestion_absences.sql (présent à la racine du dépôt) pour créer la BDD, la remplir et créer l'utilisateur ;<br>
. récupérer le code, l'ouvrir dans Visual Studio ;<br>
. définir le projet 'MediaTek86' comme projet de démarrage, puis l'exécuter ;<br>
. se connecter avec le login <code>admin_rh</code> et le mot de passe <code>Admin2026</code>.

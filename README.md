# L3 Survival

Jeu vidéo 2D en **C# / MonoGame**, réalisé dans le cadre du projet jeu vidéo de Licence 3 MIAGE.

> Vous incarnez un chat étudiant en L3 qui doit survivre à son année et décrocher son stage : courir après les offres, préparer un CV sans se laisser piéger par la procrastination, puis convaincre le recruteur en entretien. Une fois la convention de stage obtenue, un portail s'ouvre vers le monde des examens.

## Sommaire

- [Le jeu](#le-jeu)
- [Commandes](#commandes)
- [Installation et lancement](#installation-et-lancement)
- [Structure du projet](#structure-du-projet)
- [Données XML et XSD](#données-xml-et-xsd)
- [Architecture du code](#architecture-du-code)
- [Documentation](#documentation)
- [État d'avancement](#état-davancement)
- [Équipe](#équipe)

## Le jeu

Le joueur commence avec **3 vies**, qu'il garde d'une épreuve à l'autre. Toutes les règles (vies, offres, seuils, temps, vitesses) sont lues dans `XML/jeu.xml` : on peut modifier l'équilibre du jeu sans recompiler.

### Monde 1 « Bayou » : décrocher son stage

| Épreuve | Principe | Victoire | Défaite |
|---|---|---|---|
| **1. La course** | Le décor défile, le chat saute par-dessus les dossiers et les bugs et ramasse les offres de stage. La vitesse augmente à 3 puis à 6 offres. Un choc coûte 1 vie et 1 offre. | Arriver au drapeau avec au moins 3 offres | Plus de vies avec trop peu d'offres |
| **2. L'atelier CV** | Le recruteur demande un poste qui exige 3 compétences. Le joueur pose les bonnes compétences sur la planche, puis prépare et sert le CV en moins de 7 s, en évitant les pièges (Procrastination, Bug périmé, Sommeil 12 h, Malbouffe). | 3 CV servis | Plus de vies |
| **3. L'entretien** | Des compétences et des pièges tombent. Le chat les attrape pour remplir la jauge du recruteur (0 à 10), dont l'humeur passe d'énervé à neutre puis conquis. | Jauge pleine : convention de stage et portail | Plus de vies |

### Monde 2 « Campus » : les examens *(prévu)*

Une épreuve d'examen dans une salle où il faut trouver un objet et répondre à un énoncé. La structure est déjà décrite dans `jeu.xml` et `jeu.xsd`.

## Commandes

| Touche | Action |
|---|---|
| `Espace` ou `↑` | Sauter (course) |
| `←` `→` ou `Q` `D` | Se déplacer (entretien) |
| Clic gauche | Boutons du menu, ingrédients et boutons de l'atelier CV |
| `Entrée` | Valider, passer à l'écran suivant |
| `R` | Rejouer l'épreuve après une défaite |
| `Échap` | Retour au menu |

## Installation et lancement

### Prérequis

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- Les modèles MonoGame : `dotnet new install MonoGame.Templates.CSharp`
- Recommandé : JetBrains Rider

Les paquets `MonoGame.Framework.DesktopGL` et `MonoGame.Content.Builder.Task` (version 3.8) sont restaurés automatiquement par NuGet.

### Lancer le jeu

Avec Rider : ouvrir `L3_Survival.csproj`, puis cliquer sur **Run**.

En ligne de commande :

```bash
git clone [URL du dépôt]
cd L3_Survival
dotnet run
```

Les fichiers `XML/jeu.xml` et `XSD/jeu.xsd` sont copiés automatiquement à côté de l'exécutable à la compilation.

### Modifier les ressources

Les images et la police sont déclarées dans `Content/Content.mgcb`. Pour en ajouter :

```bash
dotnet tool install -g dotnet-mgcb-editor   # si l'éditeur n'est pas installé
dotnet mgcb-editor Content/Content.mgcb
```

## Structure du projet

```
L3_Survival/
├── C#/
│   ├── Program.cs, Game1.cs        démarrage et boucle de jeu
│   ├── XmlManager.cs               lecture / écriture XML générique (XmlSerializer)
│   ├── JeuData.cs, JoueurData.cs   image C# des fichiers XML (sérialisation)
│   ├── JeuXMLReader.cs             lecture séquentielle de jeu.xml (XmlReader)
│   ├── JoueurDOM.cs                manipulation de joueur.xml (DOM + XPath)
│   ├── XMLUtils.cs                 validation XSD et transformation XSLT
│   ├── Background.cs               décors en parallaxe
│   ├── Core/                       SceneManager
│   ├── Scenes/                     menu, épreuves, transitions
│   ├── Entites/                    Sprite, Entity, Joueur, Obstacle, Offre
│   ├── Models/                     règles des épreuves 2 et 3 (sans affichage)
│   └── Graphics/                   animation, feux d'artifice
├── Content/                        images, police, Content.mgcb
├── XML/jeu.xml, joueur.xml         données du jeu et profil / historique du joueur
├── XSD/jeu.xsd, joueur.xsd         schémas de validation
├── XSLT/                           joueur.xsl, historique.xsl, hiscores.xsl
├── HTML/                           exports générés par les XSLT (créé au premier enregistrement)
├── UML/                            diagrammes PlantUML
└── Doc/                            documentation et diagrammes UML
```

## Données XML et XSD

`XML/jeu.xml` contient le titre, les vies de départ, les mondes et leurs épreuves (offres, compétences exigées, obstacles, compétences de l'atelier, réglages du recruteur). Il est validé par `XSD/jeu.xsd`, qui utilise :

- l'héritage de types : `Epreuve` est abstrait, et `Course`, `AtelierCV`, `Entretien` et `EpreuveExamen` l'étendent (choix par `xsi:type`) ;
- des types simples avec restrictions (vies de 0 à 3, identifiants sur 2 chiffres, énumérations) ;
- des contraintes `key` / `keyref` / `unique` (une offre ne peut exiger qu'une compétence qui existe).

En C#, `XMLManager<T>` lit et écrit les objets avec `XmlSerializer`. `JeuData` et `JoueurData` reproduisent la structure des XML avec les attributs `[XmlRoot]`, `[XmlElement]`, `[XmlAttribute]`, `[XmlEnum]`, `[XmlInclude]` et `[XmlType]` (pour les sous-types choisis par `xsi:type`).

### Sauvegarde du joueur et XSLT

`XML/joueur.xml` (validé par `XSD/joueur.xsd`) garde le profil du joueur et l'historique de ses parties. À la fin de chaque épreuve, la scène appelle `Game1.SauvegarderEpreuve` : la partie en cours est relue puis réécrite avec `XMLManager<JoueurData>` (un `<resultat>` par épreuve, score, durée, vies restantes, offres ramassées). Quitter une épreuve avec `Échap` enregistre la partie comme `abandonnee`.

Après chaque sauvegarde, `XslCompiledTransform` génère dans `HTML/` :

- `joueur.html` à partir de `XSLT/joueur.xsl` ;
- `historique.xml` à partir de `XSLT/historique.xsl` ;
- `hiscores.html` à partir de `historique.xml` et `XSLT/hiscores.xsl`.

Le mode test (`dotnet run -- test`) valide les XML avec leurs XSD, fait un aller-retour `XmlSerializer`, lit `jeu.xml` avec `XmlReader`, interroge `joueur.xml` en XPath et lance les trois XSLT.

## Architecture du code

- **Scènes** : chaque écran hérite de la classe abstraite `Scene` (`Initialize`, `Update`, `Draw`, `Dispose`). Le `SceneManager` garde la scène active et la remplace avec `ChangeScene`.
- **Entités** : `Sprite` → `Entity` → `Joueur`, `Obstacle`, `Offre`, `ObjetTombant`. `Entity` gère la vitesse, le déplacement et les collisions (`Touche`).
- **Séparation logique / affichage** : les règles des épreuves 2 et 3 sont dans `Models` (`EpreuveAtelierCV`, `EpreuveEntretien`, `Recruteur`…). Elles se testent dans la console (`TestConsole`), et les scènes ne font que les afficher.

## Documentation

Le dossier `Doc/` contient :

- `Cahier_des_charges_L3_Survival.docx` : fiche signalétique et cahier des charges ;
- `Classes_L3_Survival.pdf` : documentation de chaque classe ;
- `Diagramme_classes_L3_Survival.pdf` : diagramme de classes UML ;
- `Schema_classes_A3.png` : schéma d'ensemble du code.

## État d'avancement

- [x] Menu principal
- [x] Lecture de `jeu.xml` validé par `jeu.xsd`
- [x] Monde 1 : course, atelier CV, entretien, enchaînement des écrans
- [x] Sauvegarde des parties (`joueur.xml`)
- [ ] Monde 2 : les examens
- [x] Score par épreuve enregistré dans `joueur.xml`
- [x] Transformations XSLT (`joueur.html`, `historique.xml`, `hiscores.html`)
- [ ] Retrait des raccourcis de test (`F2`)

## Équipe

| Membre | Rôle |
|---|---|
| [Prénom NOM] | Chef(fe) d'équipe |
| [Prénom NOM] | [à compléter] |
| [Prénom NOM] | [à compléter] |
| [Prénom NOM] | [à compléter] |

Projet réalisé en Licence 3 MIAGE, Université Grenoble Alpes.

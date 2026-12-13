# L3 Survival

**L3 Survival** est un jeu 2D développé en **C#** avec **MonoGame** (`MonoGame.Framework.DesktopGL 3.8.6.1`, `.NET 9.0`) dans le cadre de la L3 MIAGE.

Le joueur incarne un chat étudiant qui doit décrocher un stage. Le jeu enchaîne deux épreuves :

1. **La course** : un *side-scroller* où il faut ramasser des offres de stage et éviter les obstacles.
2. **L'atelier CV** : il faut composer des CV avec les bonnes compétences pour répondre aux offres.

Toutes les règles (vies, seuils, offres, compétences…) sont lues dans `XML/jeu.xml`. Les parties jouées sont sauvegardées en XML, puis exportées en HTML par XSLT.

---

## 1. Déroulement du jeu

### Menu principal
Au lancement, le jeu affiche le menu, avec deux choix : **Nouvelle partie** et **Quitter**.

### Épreuve 1 : la course
- Le niveau défile automatiquement. Le chat ne peut que **sauter**.
- **Obstacles** : des dossiers (fixes) et des bugs (qui oscillent de gauche à droite). Un contact fait perdre **une vie** et retire la dernière offre ramassée.
- **Offres** : des enveloppes dont le poste est lu dans `jeu.xml`. Chaque offre ramassée compte, et la vitesse augmente aux seuils `seuilVitesse2` et `seuilVitesse3`.
- **Victoire** : arriver au drapeau avec au moins `offresMin` offres.
- **Défaite** : plus de vies, ou pas assez d'offres à l'arrivée.
- La partie est sauvegardée automatiquement à la fin de la course, ou quand le joueur abandonne avec Échap.

### Épreuve 2 : l'atelier CV
- Le **comptoir** affiche une carte (logo ou nom) pour chaque compétence de `jeu.xml`. Certaines compétences sont des **pièges** (Someil, Sablier, Pizza).
- Chaque **commande** correspond à une offre de la course tirée au hasard, avec ses compétences exigées et un chrono (`tempsParCV`).
- Le joueur pose **3 ingrédients** sur la planche, la **prépare**, puis **sert** le CV.
  - CV correct : le compteur de CV servis augmente.
  - CV avec un piège, avec les mauvaises compétences, ou servi après la fin du chrono : le joueur perd une vie.
- **Victoire** quand `CVAServir` CV ont été servis. **Défaite** quand il n'y a plus de vies.

### Commandes
| Touche / action | Effet |
| :--- | :--- |
| **Flèches Haut/Bas**, **souris** | Choisir un bouton du menu |
| **Entrée** ou **clic** | Valider dans le menu |
| **Espace** ou **Flèche Haut** | Sauter (course) |
| **R** | Recommencer la course après une victoire ou une défaite |
| **Entrée** | Après une victoire à la course : lancer l'épreuve 2. En fin d'épreuve 2 : revenir au menu |
| **Clic** sur une carte / sur Préparer / Jeter / Servir | Jouer l'atelier CV |
| **Échap** | Sauvegarder (partie abandonnée) et quitter |

---

## 2. Structure du projet

### Dossiers
| Dossier | Contenu |
| :--- | :--- |
| `C#/` | Code source du jeu (namespace `L3_Survival`) |
| `C#/scene/` | Gestion des scènes (namespace `L3_Survival.scene`) |
| `C#/Epreuve2/` | Épreuve 2 : atelier CV (namespace `L3_Survival.Epreuve2`) |
| `Content/` | Ressources MonoGame compilées par `Content.mgcb` (sprites, `Assets/Backgrounds/Menu.png`, logos `Epreuve2/`, police `Fonts/GameFont.spritefont`) |
| `XML/` | `jeu.xml` (règles du jeu) et `joueur.xml` (profil et parties) |
| `XSD/` | `jeu.xsd` et `joueur.xsd` |
| `XSLT/` | `joueur.xsl`, `historique.xsl`, `hiscores.xsl` |
| `HTML/` | Pages générées par les XSLT |
| `Resultats_Tests/` | Sauvegardes et copies produites par les tests |
| `UML/` | Diagrammes PlantUML |

### Fichiers C#
| Fichier | Classe(s) | Rôle |
| :--- | :--- | :--- |
| `Program.cs` | `Program` | Point d'entrée (mode `test` pour les tests XML) |
| `Game1.cs` | `Game1` | Boucle MonoGame et épreuve 1 (la course) |
| `Background.cs` | `Background` | Fond défilant en boucle (parallaxe) |
| `Sprite.cs` | `Sprite` | Classe abstraite de tout objet affiché |
| `entity.cs` | `Entity` | `Sprite` avec une vitesse |
| `joueur.cs` | `Joueur` | Le chat : saut et gravité |
| `obstacle.cs` | `Obstacle` | Dossier (fixe) ou bug (oscillant) |
| `offre.cs` | `Offre` | Enveloppe à ramasser |
| `JeuData.cs` | `JeuData` + classes internes | Modèle sérialisé de `jeu.xml` |
| `JoueurData.cs` | `JoueurData` + classes internes | Modèle sérialisé de `joueur.xml` |
| `XmlManager.cs` | `XMLManager<T>` | Load / Save par `XmlSerializer` |
| `XMLUtils.cs` | `XMLUtils` | Validation XSD et transformation XSLT |
| `JeuXMLReader.cs` | `JeuXMLReader` | Lecture séquentielle (`XmlReader`) de `jeu.xml` |
| `JoueurDOM.cs` | `JoueurDOM` | Manipulation DOM / XPath de `joueur.xml` |
| `scene/Scene.cs` | `Scene` | Classe abstraite des scènes |
| `scene/SceneManager.cs` | `SceneManager` | Singleton qui gère la scène courante |
| `scene/MenuScene.cs` | `MenuScene` | Menu principal |
| `Epreuve2/World1Trial2Scene.cs` | `World1Trial2Scene` | Scène de l'atelier CV |
| `Epreuve2/EpreuveAtelierCV.cs` | `EpreuveAtelierCV` | Règles de l'épreuve 2 |
| `Epreuve2/AffichageEpreuve2.cs` | `AffichageEpreuve2` | Dessin et zones cliquables |
| `Epreuve2/CommandeCV.cs` | `CommandeCV`, `ResultatCV` | Commande à servir et résultat de la vérification |
| `Epreuve2/PlancheAssemblage.cs` | `PlancheAssemblage` | Planche (3 ingrédients max) |
| `Epreuve2/Ingredient.cs` | `Ingredient` | Ingrédient créé à partir d'une compétence |

---

## 3. Architecture des classes

### Héritage
| Classe mère | Classes filles |
| :--- | :--- |
| `Game` (MonoGame) | `Game1` |
| `Sprite` (abstraite) | `Entity` |
| `Entity` | `Joueur`, `Obstacle`, `Offre` |
| `Scene` (abstraite) | `MenuScene`, `World1Trial2Scene` |
| `JeuData.Epreuve` (abstraite) | `Course`, `AtelierCV`, `EpreuveExamen` |
| `JeuData.Monde` | `MondeExamens` |

### Relations principales
| Classe | Contient / utilise | Multiplicité | Rôle |
| :--- | :--- | :--- | :--- |
| `Game1` | `Joueur` | 0..1 | Le chat de la course |
| `Game1` | `Obstacle`, `Offre` | 0..* | Éléments du niveau |
| `Game1` | `JeuData` | 1 | Règles lues dans `jeu.xml` |
| `Game1` | `SceneManager` | 1 | Délègue `Update` / `Draw` quand une scène est active |
| `SceneManager` | `Scene` | 0..1 | Scène courante (`null` = la course) |
| `World1Trial2Scene` | `EpreuveAtelierCV`, `AffichageEpreuve2` | 1 | Règles et affichage de l'épreuve 2 |
| `EpreuveAtelierCV` | `Ingredient` | 0..* | Comptoir |
| `EpreuveAtelierCV` | `PlancheAssemblage` | 1 | Planche d'assemblage |
| `EpreuveAtelierCV` | `CommandeCV` | 0..* | File des commandes |
| `PlancheAssemblage` | `Ingredient` | 0..3 | Ingrédients posés |
| `CommandeCV` | `Ingredient` | 0..* | Compétences exigées |
| `JeuData` | `Monde` → `Epreuve` | 0..* | Mondes et épreuves du jeu |
| `JoueurData` | `Partie` → `Progression`, `Resultat` | 0..* | Historique des parties |

### Résultats possibles d'un CV (`ResultatCV`)
| Valeur | Signification |
| :--- | :--- |
| `REUSSI` | Toutes les compétences demandées, aucun piège |
| `PIEGE` | Au moins un ingrédient piège |
| `MAUVAIS_INGREDIENTS` | Il manque une compétence demandée |
| `PAS_PREPARE` | La planche n'a pas été préparée |
| `TEMPS_ECOULE` | Le chrono est terminé |

### Contrôles des données XML
| Donnée | Contrainte |
| :--- | :--- |
| `idE`, `idO`, `idC`, `idJ`, `idP` | 2 chiffres |
| `viesInitiales`, `viesRestantes` | entre 0 et 3 |
| `offresMin`, `seuilVitesse2`, `seuilVitesse3`, `tempsParCV`, `score` | positifs |

---

## 4. Fichiers XML et traitements

| Technique | Où | Rôle |
| :--- | :--- | :--- |
| Sérialisation (`XmlSerializer`) | `XMLManager<T>`, `Game1`, `Program` | Charger `jeu.xml` et sauvegarder `joueur.xml` |
| Validation XSD | `XMLUtils`, `Program` | Vérifier `jeu.xml` / `joueur.xml` avec `jeu.xsd` / `joueur.xsd` |
| `XmlReader` | `JeuXMLReader`, `Program` | Parcours séquentiel (structure, liste des `idO`) |
| DOM + XPath | `JoueurDOM`, `Program` | Statuts, scores, ajout d'une partie |
| XSLT | `Game1`, `XMLUtils`, `Program` | Générer `joueur.html`, `historique.xml` puis `hiscores.html` |

À chaque fin de partie, `Game1` ajoute une `Partie` dans `Resultats_Tests/joueur_test.xml`. Il régénère ensuite les exports HTML dans `HTML/`.

---

## 5. Diagrammes UML

Les diagrammes sont écrits en PlantUML (`.puml`), chacun avec son rendu `.pdf` :

| Diagramme | Fichier |
| :--- | :--- |
| Classes (essentiel) | `L3_Survival_diagrammeclasses` |
| Séquence (une partie complète) | `L3_Survival_diagrammesequence` |
| Cas d'utilisation | `L3_Survival_diagramme_casutilisation` |
| Fonctionnel (activité) | `L3_Survival_diagrammefonctionnel` |

Ils se régénèrent avec PlantUML (plugin PlantUML de Rider ou VS Code, ou `plantuml.jar`). Graphviz est nécessaire pour les diagrammes de classes et de cas d'utilisation.

---

## 6. Compilation et exécution

Les images de `Content/` doivent être référencées dans `Content/Content.mgcb` (avec **MGCB Editor**). Elles sont alors compilées en `.xnb` et chargées par `Content.Load<Texture2D>(...)`.

À la racine du projet :

```powershell
dotnet build          # compiler
dotnet run            # lancer le jeu
dotnet run -- test    # lancer seulement les tests XML (validation, sérialisation, XPath, XSLT)
```

Si une exception survient au lancement, elle est écrite dans `erreur.txt` à la racine.

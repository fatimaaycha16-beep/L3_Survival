# L3 Survival

**L3 Survival** est un jeu de course et d'évitement en 2D (style *endless runner* / *side-scroller*) développé en **C#** avec le framework **MonoGame** (`.NET 9.0`) dans le cadre du parcours L3 MIAGE.

---

## 1. Présentation du jeu

### Concept et objectifs
Le joueur incarne un étudiant de L3 qui doit courir à travers un environnement universitaire en défilement continu :
* **Éviter les obstacles** (dossiers administratifs, bugs, etc.) qui arrivent face à lui. Chaque collision fait perdre une vie.
* **Collecter des offres** (enveloppes représentant des offres de stage ou d'alternance) pour augmenter son score et accélérer le rythme de la course.
* **Survivre** tant qu'il lui reste des vies (initialisées depuis le fichier de configuration XML `jeu.xml`).

### Commandes (Contrôles)
| Touche | Action |
| :--- | :--- |
| **Flèche Gauche** ou **Q** | Déplacer le joueur vers la gauche |
| **Flèche Droite** ou **D** | Déplacer le joueur vers la droite |
| **Espace** ou **Flèche Haut** | Sauter par-dessus les obstacles |
| **Échap (`Esc`)** | Quitter le jeu |

---

## 2. Structure du projet

```text
L3_Survival/
├── C#/
│   ├── Program.cs         # Point d'entrée de l'application et capture des erreurs
│   ├── Game1.cs           # Boucle principale du jeu (MonoGame)
│   ├── Background.cs      # Gestion des décors en parallaxe
│   ├── entity.cs          # Classe mère des entités interactives
│   ├── joueur.cs          # Logique du personnage joueur (déplacements, saut, gravité)
│   ├── obstacle.cs        # Gestion des obstacles à éviter
│   └── offre.cs           # Gestion des offres (enveloppes) à collecter
├── Content/
│   ├── Content.mgcb       # Pipeline de compilation des ressources MonoGame
│   ├── sky1.png           # Arrière-plan : ciel
│   ├── building.png       # Plan intermédiaire : bâtiments universitaires
│   ├── ground.png         # Premier plan : sol
│   ├── Obstacle (2).png   # Sprite des obstacles (pile de dossiers)
│   └── envelope.png       # Sprite des offres à ramasser
└── XML/
    └── jeu.xml            # Données de configuration du jeu (titre, vies, monde, épreuve)
```

---

## 3. Description détaillée des classes

Toutes les classes du projet appartiennent à l'espace de noms `namespace L3_Survival`.

### `Program.cs`
* **Rôle :** Point d'entrée principal (`Main`) de l'application.
* **Fonctionnement :** Instancie et lance la boucle principale `Game1`. Encapsule l'exécution dans un bloc `try / catch` qui enregistre automatiquement toute exception critique dans un fichier `erreur.txt` à la racine du projet afin de faciliter le débogage.

### `Game1.cs`
* **Rôle :** Cœur du moteur de jeu (hérite de `Microsoft.Xna.Framework.Game`).
* **Fonctionnement :**
    * **`Initialize()` :** Initialise le `Joueur` à sa position de départ sur le sol (`SolY = 400`) ainsi que les listes d'`Obstacle` et d'`Offre`.
    * **`LoadContent()` :**
        * Lit le fichier `XML/jeu.xml` (via `XmlDocument` et `XmlNamespaceManager`) pour récupérer le titre du jeu, le nombre de vies initiales, le nom du monde et le nom de l'épreuve, puis met à jour le titre de la fenêtre.
        * Charge les textures compilées (`.xnb`) depuis le `ContentManager` (`sky1`, `building`, `ground`, `Obstacle (2)`, `envelope`).
        * Instancie les trois couches de décor en parallaxe (`fondSky`, `fondBuilding`, `fondGround`).
    * **`Update(GameTime)` :** Met à jour les arrière-plans, les déplacements du joueur, le défilement des obstacles et des offres, ainsi que les collisions (perte de vie lors d'un impact avec un obstacle, gain de points et accélération lors de la collecte d'une enveloppe).
    * **`Draw(GameTime)` :** Affiche successivement les calques de décor, les offres non collectées, les obstacles et le joueur à l'écran via `SpriteBatch`.

### `Background.cs`
* **Rôle :** Gère un calque d'arrière-plan défilant en boucle infinie (effet de parallaxe).
* **Fonctionnement :**
    * Duplique horizontalement une même texture (`_posX1` et `_posX2`) pour assurer une transition continue sans coupure visuelle.
    * Applique une vitesse propre à chaque plan (`vitesseBase` lente pour le ciel, moyenne pour les bâtiments, rapide pour le sol) modulée par un `multiplicateurVitesse` qui augmente au fil de la partie.

### `Entity.cs` (`entity.cs`)
* **Rôle :** Classe de base représentant toute entité physique placée dans le monde du jeu.
* **Fonctionnement :**
    * Stocke la `Position` (`Vector2`), la `Vitesse` (`Vector2`), les dimensions (`Width`, `Height`) et calcule automatiquement la boîte de collision (`Bounds` de type `Rectangle`).
    * Fournit la méthode `Touche(Entity autre)` basée sur `Rectangle.Intersects` pour détecter les collisions.
    * Intègre un compteur de collisions (`NbCollisions`, limité par `MaxCollisions = 3`) et une propriété `EstArrete` pour figer l'entité après trop d'impacts.

### `Joueur.cs` (`joueur.cs`)
* **Rôle :** Représente le personnage contrôlé par l'utilisateur.
* **Fonctionnement :**
    * Gère les déplacements horizontaux (`_vitesseX`) via le clavier (`Q`/`D` ou flèches directionnelles).
    * Gère la physique verticale : impulsion de saut (`_forceSaut`) uniquement lorsque le personnage est au sol (`_estAuSol`), application continue de la gravité (`_gravite`) et détection de l'atterrissage sur `SolY`.

### `Obstacle.cs` (`obstacle.cs`)
* **Rôle :** Représente un obstacle que le joueur doit esquiver (hérite de `Entity`).
* **Fonctionnement :**
    * Possède un attribut `TypeObstacle` (ex. `"dossier"`, `"bug"`) correspondant aux définitions du schéma XML.
    * Sa méthode `Update(GameTime, float vitesseX)` le fait défiler de droite à gauche proportionnellement au temps écoulé (`ElapsedGameTime`) et à la vitesse de la course.

### `Offre.cs` (`offre.cs`)
* **Rôle :** Représente un objet bonus (enveloppe) à collecter par le joueur (hérite de `Entity`).
* **Fonctionnement :**
    * Contient le libellé de l'offre (`TitreOffre`) et un indicateur d'état (`EstCollectee`).
    * Défile vers la gauche tant qu'elle n'a pas été ramassée par le joueur ; une fois collectée, elle disparaît de l'affichage jusqu'à sa réapparition.

---

## 4. Compilation et exécution

### Gestion des ressources (Content Pipeline)
MonoGame nécessite que les images `.png` placées dans `Content/` soient référencées et compilées dans `Content/Content.mgcb` (via **MGCB Editor**) afin de générer les fichiers `.xnb` utilisés par `Content.Load<Texture2D>(...)`.

### Commandes terminal
À la racine du projet (`L3_Survival/`) :

```powershell
# Compiler le projet
dotnet build

# Lancer le jeu
dotnet run
```
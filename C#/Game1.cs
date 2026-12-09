using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace L3_Survival;

/// <summary>
/// Classe principale du jeu L3_Survival : orchestre la boucle MonoGame,
/// recupere les regles depuis jeu.xml via XMLManager.cs et affiche le jeu.
/// </summary>
public class Game1 : Game
{
    // les methodes fournit par monogame on les a utiliser depuis game :
    // gere la fenetre (taille, plein ecran) et le peripherique graphique.
    private readonly GraphicsDeviceManager _graphics;

    // permet de dessiner les textures/sprites par lot dans Draw().
    private SpriteBatch _spriteBatch;

    // tracer des rectangles pleins (barre de progression, fond fin de partie, sol de secours).
    private Texture2D _pixel;

    // represente le personnage joueur (position, saut, Bounds).
    private Joueur _joueur;

    // contient les donnees globales du jeu lues dans jeu.xml (_Titre, _ViesInitiales, listeMonde).
    private JeuData _donneesJeu;

    // contient les regles et listes specifiques a l'epreuve Course (_OffresMin, _SeuilVitesse2/3, _Offres, _Obstacles).
    private JeuData.Course _course;

    // Texture du ciel en arriere-plan.
    private Texture2D _sky;

    // Texture des obstacles de type "dossier" (pile de livres/dossiers).
    private Texture2D _book;

    // Texture des obstacles mobiles de type "bug".
    private Texture2D _bug;

    // Texture des enveloppes representant les offres a collecter.
    private Texture2D _envelope;

    // Texture du drapeau marquant la fin de la course (DistanceFin).
    private Texture2D _flag;

    // Texture d'un coeur plein (vie restante).
    private Texture2D _heartFull;

    // Texture d'un coeur vide (vie perdue).
    private Texture2D _heartEmpty;

    // Planche de sprites du chat (animation de marche).
    private Texture2D _catWalk;

    // Calque parallaxe des batiments (defilement lent).
    private Background _fondBatiments;

    // Calque parallaxe des arbres (defilement intermediaire).
    private Background _fondArbres;

    // Texture du sol defilant au premier plan.
    private Texture2D _ground;

    // Largeur fixe de la fenetre en pixels.
    private const int Largeur = 850;

    // Hauteur fixe de la fenetre en pixels.
    private const int Hauteur = 500;

    // Ordonnee Y du sol sur lequel marche et atterrit le joueur.
    private const int SolY = 380;

    // Distance totale a parcourir pour atteindre l'arrivee de la course.
    private const float DistanceFin = 3600f;

    // Facteur d'echelle applique au calque des arbres.
    private const float EchelleArbres = 0.95f;

    // Nombre d'obstacles de type "bug" declares.
    private const int NbBugs = 6;

    // Nombre d'obstacles de type "dossier" declares.
    private const int NbDossiers = 6;

    // Vitesses de defilement en pixels par seconde (index 0 inutilise, 1=V1, 2=V2, 3=V3).
    private static readonly float[] VitessesNiveau = { 0f, 192f, 288f, 408f };

    // Hauteurs Y possibles pour placer les enveloppes/offres.
    private static readonly int[] HauteursOffres = { 310, 275, 245 };

    // Regles lues depuis jeu.xml via XMLManager (les valeurs par defaut sont definies dans JeuData et Course).

    // Nombre de vies restantes de la partie.
    private int _vies;

    // Nombre d'offres ramassees par le joueur.
    private int _offresCollectees;

    // Vitesse courante de defilement en pixels par seconde.
    private float _vitesse;

    // Distance parcourue depuis le debut de l'epreuve.
    private float _distance;

    // Temps ecoule depuis le debut de la partie en secondes.
    private float _temps;

    // Decalage horizontal courant du sol en pixels.
    private float _solDecalage;

    // Temps cumule de marche au sol en secondes pour l'animation du chat.
    private float _tempsMarche;

    // Vrai si la condition de victoire est atteinte a l'arrivee.
    private bool _victoire;

    // Vrai si la partie est perdue (plus de vies ou objectifs non atteints).
    private bool _defaite;

    // Generateur pseudo-aleatoire pour les positions et phases.
    private readonly Random _hasard = new Random();

    // Liste des obstacles du niveau (chaque Obstacle porte MondeX, Phase, DejaTouche).
    private readonly List<Obstacle> _obstacles = new();

    // Liste des offres du niveau (chaque Offre porte MondeX, BaseY, EstCollectee).
    private readonly List<Offre> _offres = new();

    /// <summary>
    /// Constructeur de Game1 : initialise GraphicsDeviceManager, la taille de fenetre,
    /// le dossier Content et la visibilite du curseur souris.
    /// </summary>
    public Game1() {
        _graphics = new GraphicsDeviceManager(this) {
            PreferredBackBufferWidth = Largeur,
            PreferredBackBufferHeight = Hauteur
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    /// <summary>
    /// Parcourt les mondes et epreuves de JeuData pour recuperer la premiere epreuve Course.
    /// </summary>
    private static JeuData.Course ExtraireCourse(JeuData jeu) {
        if (jeu == null || jeu.listeMonde == null)
            return null;

        foreach (JeuData.Monde monde in jeu.listeMonde) {
            if (monde == null || monde.listeEpreuve == null)
                continue;

            foreach (JeuData.Epreuve epreuve in monde.listeEpreuve) {
                if (epreuve is JeuData.Course course)
                    return course;
            }
        }

        return null;
    }

    /// <summary>
    /// Initialise la partie : charge XML/jeu.xml via XMLManager.cs et extrait la course.
    /// </summary>
    protected override void Initialize() {
        string cheminXml = Path.Combine(AppContext.BaseDirectory, "XML", "jeu.xml");
        if (File.Exists(cheminXml)) {
            try {
                var xmlManager = new XMLManager<JeuData>();
                _donneesJeu = xmlManager.Load(cheminXml);
                _course = ExtraireCourse(_donneesJeu);
            }catch (Exception ex) {
                Console.WriteLine($"Erreur chargement XML ({cheminXml}) : {ex.Message}");
            }
        }

        // Instanciation par defaut si le fichier XML est absent ou incomplet.
        if (_donneesJeu == null)
            _donneesJeu = new JeuData();
        if (_course == null)
            _course = new JeuData.Course();

        base.Initialize();
    }

    /// <summary>
    /// Charge une texture via le pipeline Content de MonoGame.
    /// </summary>
    private Texture2D ChargerImage(string nom) {
        try {
            return Content.Load<Texture2D>(nom);
        }catch {
            Console.WriteLine("[IMAGE MANQUANTE] " + nom);
            return null;
        }
    }

    /// <summary>
    /// Charge les textures du jeu, cree la texture 1x1 _pixel, instancie les calques
    /// Background et lance Recommencer().
    /// </summary>
    protected override void LoadContent() {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _sky = ChargerImage("sky1");
        _book = ChargerImage("Obstacle (2)");
        _bug = ChargerImage("bug");
        _envelope = ChargerImage("envelope");
        _flag = ChargerImage("finish_flag");
        _heartFull = ChargerImage("icon_heart_full");
        _heartEmpty = ChargerImage("icon_heart_empty");
        _catWalk = ChargerImage("cat_walk_side");
        _ground = ChargerImage("ground1");

        Texture2D batiments = ChargerImage("building_strip");
        Texture2D arbres = ChargerImage("tree_strip");

        if (batiments != null)
            _fondBatiments = new Background(batiments, SolY - batiments.Height, 0.25f, Largeur);
        if (arbres != null)
            _fondArbres = new Background(arbres, SolY - arbres.Height * EchelleArbres, 0.5f, Largeur, EchelleArbres);

        Window.Title = _donneesJeu._Titre;

        // les textures sont chargees : on peut creer le joueur et le niveau
        Recommencer();
    }

    /// <summary>
    /// Reinitialise et remplit les listes d'obstacles et d'offres selon les donnees XML.
    /// </summary>
    private void CreerNiveau() {
        _obstacles.Clear();
        _offres.Clear();

        Rectangle sourceLivre = new Rectangle(99, 328, 839, 431);
        Rectangle sourceEnveloppe = new Rectangle(209, 127, 1041, 619);
        Rectangle? sourceBug = null;
        if (_bug != null && _bug.Width > 200)
            sourceBug = new Rectangle(291, 129, 284, 214);

        int nbObstacles = NbBugs + NbDossiers;
        for (int i = 0; i < nbObstacles; i++) {
            bool estBug = (i % 2 == 1);
            int w = estBug ? 34 : 42;
            int h = estBug ? 28 : 44;

            Texture2D textureObs = estBug ? _bug : _book;
            Rectangle? sourceObs = estBug ? sourceBug : sourceLivre;

            // Position coin haut-gauche : y = SolY - h pour poser l'obstacle sur le sol.
            float mondeX = 760 + i * 230 + (float)_hasard.NextDouble() * 50f;
            Obstacle obs = new Obstacle(textureObs, sourceObs, mondeX + 100 - w / 2f, SolY - h, w, h, estBug ? "bug" : "dossier");
            obs.MondeX = mondeX;
            obs.Phase = (float)_hasard.NextDouble() * 6f;
            obs.DejaTouche = false;
            _obstacles.Add(obs);
        }

        List<JeuData.Offre> offresXml = _course._Offres.listeOffre;
        for (int j = 0; j < offresXml.Count; j++) {
            string titre = offresXml[j]._Poste;
            float mondeX = 450 + j * 330 + (float)_hasard.NextDouble() * 40f;
            int baseY = HauteursOffres[j % HauteursOffres.Length];

            Offre offre = new Offre(_envelope, sourceEnveloppe, mondeX + 100 - 46 / 2f, baseY - 16, 46, 32, titre);
            offre.MondeX = mondeX;
            offre.BaseY = baseY;
            offre.EstCollectee = false;
            _offres.Add(offre);
        }
    }

    /// <summary>
    /// Calcule le niveau de vitesse courant (1, 2 ou 3) en fonction des offres collectees.
    /// </summary>
    private int Niveau() {
        if (_offresCollectees >= _course._SeuilVitesse3) return 3;
        if (_offresCollectees >= _course._SeuilVitesse2) return 2;
        return 1;
    }

    /// <summary>
    /// Retourne vrai si le bas de la boite de collision du joueur atteint le sol.
    /// </summary>
    private bool EstAuSol() {
        return _joueur.Bounds.Bottom >= SolY;
    }

    /// <summary>
    /// Met a jour la logique de la frame : touches Escape/R, deplacement du joueur,
    /// defilement, collisions avec obstacles/offres et conditions de victoire/defaite.
    /// </summary>
    protected override void Update(GameTime gameTime) {
        KeyboardState clavier = Keyboard.GetState();
        if (clavier.IsKeyDown(Keys.Escape))
            Exit();

        if ((_victoire || _defaite) && clavier.IsKeyDown(Keys.R)) {
            Recommencer();
            return;
        }

        if (_victoire || _defaite) {
            base.Update(gameTime);
            return;
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _temps += dt;

        int niveau = Niveau();
        _vitesse = VitessesNiveau[niveau];

        _joueur.Update(gameTime);

        _distance += _vitesse * dt;

        foreach (Obstacle obs in _obstacles) {
            float x = obs.MondeX - _distance + 100 - obs.Width / 2f;
            if (obs.TypeObstacle == "bug")
                x += (float)Math.Sin(_temps * (1.8f + 1.2f * niveau) + obs.Phase) * 45f;

            obs.Position = new Vector2(x, SolY - obs.Height);
            obs.Update(gameTime);
        }

        foreach (Offre offre in _offres) {
            offre.Position = new Vector2(offre.MondeX - _distance + 100 - offre.Width / 2f, offre.BaseY - offre.Height / 2f);
            offre.Update(gameTime);
        }

        foreach (Obstacle obs in _obstacles) {
            if (!obs.DejaTouche && _joueur.Bounds.Intersects(obs.Bounds)) {
                obs.DejaTouche = true;
                _vies--;
                _offresCollectees = Math.Max(0, _offresCollectees - 1);

                if (_vies <= 0){
                    _vies = 0;
                    _defaite = true;
                }
                break;
            }
        }

        foreach (Offre offre in _offres) {
            // Une offre collectee passe EstCollectee = true (IsActive = false) et n'est plus testee.
            if (!offre.EstCollectee && _joueur.Bounds.Intersects(offre.Bounds)) {
                offre.EstCollectee = true;
                _offresCollectees++;
            }
        }

        if (_fondBatiments != null)
            _fondBatiments.Update(gameTime, _vitesse / 60f);
        if (_fondArbres != null)
            _fondArbres.Update(gameTime, _vitesse / 60f);

        _solDecalage += _vitesse * dt;
        if (_solDecalage >= 150f)
            _solDecalage -= 150f;

        if (EstAuSol())
            _tempsMarche += dt;

        if (!_defaite && _distance >= DistanceFin) {
            _victoire = _offresCollectees >= _course._OffresMin;
            _defaite = !_victoire;
        }

        if (_victoire)
            Window.Title = "VICTOIRE ! Epreuve 1 validee (" + _offresCollectees + " offres) - R pour rejouer";
        else if (_defaite)
            Window.Title = (_vies <= 0 ? "GAME OVER - plus de coeurs" : "GAME OVER - il faut au moins " + _course._OffresMin + " offres") + " - R pour recommencer";
        else
            Window.Title = _donneesJeu._Titre + " | Vies : " + _vies + " | Offres : " + _offresCollectees + "/" + _course._Offres.listeOffre.Count + " (min " + _course._OffresMin + ") | V" + Niveau();

        base.Update(gameTime);
    }

    /// <summary>
    /// Dessine a l'ecran le ciel, les decors, le drapeau, les offres, les obstacles,
    /// le joueur, les coeurs, la barre de progression et l'ecran de fin.
    /// </summary>
    protected override void Draw(GameTime gameTime) {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        if (_sky != null)
            _spriteBatch.Draw(_sky, new Rectangle(0, 0, Largeur, SolY), Color.White);

        if (_fondBatiments != null)
            _fondBatiments.Draw(_spriteBatch);
        if (_fondArbres != null)
            _fondArbres.Draw(_spriteBatch);
        DessinerSol();

        float xDrapeau = DistanceFin - _distance + 100;
        if (_flag != null && xDrapeau > -100 && xDrapeau < Largeur + 100)
            _spriteBatch.Draw(_flag, new Rectangle((int)xDrapeau, SolY - 130, 65, 130), Color.White);

        // Chaque sprite se dessine via Sprite.Draw (les elements inactifs sont ignores).
        foreach (Offre offre in _offres)
            offre.Draw(_spriteBatch);

        foreach (Obstacle obs in _obstacles) {
            obs._Color = obs.DejaTouche ? Color.White * 0.45f : Color.White;
            obs.Draw(_spriteBatch);
        }

        DessinerChat();

        for (int i = 0; i < _donneesJeu._ViesInitiales; i++){
            Texture2D coeur = i < _vies ? _heartFull : _heartEmpty;
            if (coeur != null)
                _spriteBatch.Draw(coeur, new Rectangle(14 + i * 34, 8, 28, 28), Color.White);
        }

        _spriteBatch.Draw(_pixel, new Rectangle(30, 486, 790, 8), Color.Black);
        _spriteBatch.Draw(_pixel,
            new Rectangle(30, 486, (int)(790 * MathHelper.Clamp(_distance / DistanceFin, 0f, 1f)), 8),
            Color.Gold);

        if (_victoire || _defaite) {
            Color fond = _victoire ? Color.DarkGreen : Color.DarkRed;
            _spriteBatch.Draw(_pixel, new Rectangle(150, 180, 550, 100), fond * 0.85f);
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    /// <summary>
    /// Dessine la bande de sol et repete horizontalement la texture _ground selon _solDecalage.
    /// </summary>
    private void DessinerSol() {
        _spriteBatch.Draw(_pixel, new Rectangle(0, SolY, Largeur, Hauteur - SolY), Color.SandyBrown);

        if (_ground == null)
            return;

        Rectangle? source = null;
        if (_ground.Width == 64)
            source = new Rectangle(7, 8, 50, 44);

        int largeurTuile = 150;
        int hauteurTuile = 132;

        for (int x = -(int)_solDecalage; x < Largeur; x += largeurTuile)
            _spriteBatch.Draw(_ground, new Rectangle(x, SolY, largeurTuile, hauteurTuile), source, Color.White);
    }

    /// <summary>
    /// Dessine le personnage du joueur (_catWalk) avec son animation de marche au sol.
    /// </summary>
    private void DessinerChat() {
        if (_catWalk == null)
            return;

        // Mise a jour de la frame d'animation avant l'appel a Draw().
        _joueur.Frame = EstAuSol() ? (int)(_tempsMarche / 0.13f) % 4 : 0;
        _joueur.Draw(_spriteBatch);
    }

    /// <summary>
    /// Reinitialise toutes les variables d'etat de partie, recree le joueur et regenere le niveau.
    /// </summary>
    private void Recommencer() {
        _vies = _donneesJeu._ViesInitiales;
        _offresCollectees = 0;
        _vitesse = VitessesNiveau[1];
        _distance = 0f;
        _temps = 0f;
        _solDecalage = 0f;
        _tempsMarche = 0f;

        _victoire = false;
        _defaite = false;

        // Coin haut-gauche de la boite 22 x 34 posee sur SolY (380 - 34 = 346).
        _joueur = new Joueur(_catWalk, 100, SolY - 34, 22, 34, SolY);
        _joueur.SetZoneJeu(new Rectangle(0, 0, Largeur, Hauteur));
        CreerNiveau();
    }
}
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Xsl; //pour les fichier xslt  cest pour transformer les xml avec les feuilles xslt
using L3_Survival.scene;
using L3_Survival.Epreuve2;

namespace L3_Survival;

/// <summary>
/// Classe principale du jeu L3_Survival: rchestre la boucle MonoGame et recupere les regles depuis jeu.xml via XMLManager.cs et affiche le jeu
/// </summary>
public class Game1 : Game
{
    // les methodes fournit par monogame on les a utiliser depuis game ils gere la fenetre (taille,plein ecran) et le peripherique graphique
    private readonly GraphicsDeviceManager _graphics;

    //permet de dessiner les textures et sprites par lot dans Draw()
    private SpriteBatch _spriteBatch;

    private Texture2D _pixel;

    //represente le personnage joueur avce ca position,saut et Bounds
    private Joueur _joueur;

    // contient les donnees globales du jeu lues dans jeu.xml (_Titre,_ViesInitiales,listeMonde).
    private JeuData _donneesJeu;

    //contient les regles et listes specifiques a l'epreuve Course (_OffresMin,_SeuilVitese2/3,_Offres,_Obstacles).
    private JeuData.Course _course;

    //Texture du ciel en arriere plan.
    private Texture2D _sky;

    //texture des obstacles de type dossier dans limage
    private Texture2D _book;

    //texture des obstacles mobiles de type bug
    private Texture2D _bug;

    //texture des enveloppes representant les offres a collecter
    private Texture2D _envelope;

    //texture du drapeau marquant la fin de la course (DistanceFin)
    private Texture2D _flag;

    //coeur plein cest la vie restante
    private Texture2D _heartFull;

    //coeur vide cest la vie perdue
    private Texture2D _heartEmpty;

    //le chat et cets le joueur
    private Texture2D _catWalk;

    //defilement leng pour les batimants
    private Background _fondBatiments;

    //calque parallaxe des arbres  et cest defilement intermediaire
    private Background _fondArbres;

    //texture du sol defilant au premier plan
    private Texture2D _ground;

    // Largeur fixe de la fenetre
    public const int Largeur = 850;

    //hauteur fixe de la fenetre 
    public const int Hauteur = 500;

    //ordonnee Y du sol sur lequel marche et atterrit le joueur
    private const int SolY = 380;

    //distance totale a parcourir pour atteindre l'arrivee de la course
    private const float DistanceFin = 3600f;

    //hacteur dechelle applique au calque des arbres
    private const float EchelleArbres = 0.95f;

    //vitesses de defilement en pixels par seconde (index 0 inutilise,1=V1,2=V2,3=V3)
    private static readonly float[] VitessesNiveau = { 0f, 192f, 288f, 408f };

    //Hauteurs Y possibles pour placer les enveloppes/offres
    private static readonly int[] HauteursOffres = { 310, 275, 245 };

    //regles lues depuis jeu.xml via XMLManager et donc cvd les valeurs par defaut sont definies dans JeuData et Course

    private int _vies;
    private int _offresCollectees;
    private float _vitesse;
    private float _distance;
    private float _temps;
    private float _solDecalage;
    private float _tempsMarche;
    private bool _victoire;
    private bool _defaite;

    //generateur pseudo-aleatoire pour les positions et phases
    private readonly Random _hasard = new Random();

    //liste des obstacles du niveau cad chaque Obstacle porte TypeObstacle,MondeX,Phase,DejaTouche
    private readonly List<Obstacle> _obstacles = new();

    //liste des offres du niveau on a pour chaque Offre porte MondeX,BaseY,EstCollectee
    private readonly List<Offre> _offres = new();

    //pour sauvegarder une seule fois a la fin de la partie et garder les IdO ramasser
    private bool _partieSauvegardee = false;
    private readonly List<string> _offresIdO = new();

    //gestionnaire de scenes
    private SceneManager _sceneManager;

    // police de caracteres partagee avec les scenes
    private SpriteFont _font;

    //donnees de lepreuve 2 lues dans jeu.xml 
    private JeuData.AtelierCV _atelierCV;

    public Texture2D _Pixel => _pixel;
    public SpriteFont _Font => _font;
    public JeuData.Course _Course => _course;
    public JeuData.AtelierCV _AtelierCV => _atelierCV;
    public int _Vies => _vies;

    //<summary>
    //Constructeur de Game1 cad initialise GraphicsDeviceManager+ la taille de fenetre +le dossier Content et la visibilite du curseur souris
    //</summary>
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Largeur,
            PreferredBackBufferHeight = Hauteur
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _sceneManager = SceneManager._Instance;
        _sceneManager._Game = this;
    }

    /// <summary>
    ///Parcourt les mondes et epreuves de JeuData pour recuperer la premiere epreuve Course
    /// </summary>
    private static JeuData.Course ExtraireCourse(JeuData jeu)
    {
        if (jeu == null || jeu.listeMonde == null)
        {
            return null;
        }

        foreach (JeuData.Monde monde in jeu.listeMonde)
        {
            if (monde == null || monde.listeEpreuve == null)
            {
                continue;
            }

            foreach (JeuData.Epreuve epreuve in monde.listeEpreuve)
            {
                if (epreuve is JeuData.Course course)
                {
                    return course;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Parcourt les mondes et epreuves de JeuData pour recuperer la premiere epreuve ateliercv meme comme celle de extrairecourse
    /// </summary>
    private static JeuData.AtelierCV ExtraireAtelierCV(JeuData jeu)
    {
        if (jeu == null || jeu.listeMonde == null)
            return null;

        foreach (JeuData.Monde monde in jeu.listeMonde)
        {
            if (monde == null || monde.listeEpreuve == null)
                continue;

            foreach (JeuData.Epreuve epreuve in monde.listeEpreuve)
            {
                if (epreuve is JeuData.AtelierCV atelier)
                    return atelier;
            }
        }

        return null;
    }

    /// <summary>
    ///initialise la partie  charge XML et jeu.xml via XMLManager.cs et extrait la course
    /// </summary>
    protected override void Initialize()
    {

        string cheminXml = Path.Combine(ObtenirDossierProjet(), "XML", "jeu.xml");
        if (!File.Exists(cheminXml))
            throw new FileNotFoundException("jeu.xml introuvable", cheminXml);

        _donneesJeu = new XMLManager<JeuData>().Load(cheminXml);
        _course = ExtraireCourse(_donneesJeu);
        _atelierCV = ExtraireAtelierCV(_donneesJeu);
        if (_course == null || _course._Offres?.listeOffre == null || _course._Offres.listeOffre.Count == 0)
        {
            throw new InvalidDataException("jeu.xml ne contient pas d'epreuve Course avec des offres");
        }

        base.Initialize();
    }

    /// <summary>
    ///charge une texture via le pipeline Content de MonoGame
    /// </summary>
    private Texture2D ChargerImage(string nom)
    {
        try
        {
            return Content.Load<Texture2D>(nom);
        }
        catch
        {
            Console.WriteLine("[IMAGE MANQUANTE] " + nom);
            return null;
        }
    }

    /// <summary>
    ///charge les textures du jeu et cree la texture 1x1 _pixel+ instancie les calques Background et lance Recommencer
    /// </summary>
    protected override void LoadContent()
    {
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
        {
            _fondBatiments = new Background(batiments, SolY - batiments.Height, 0.25f, Largeur);
        }

        if (arbres != null)
        {
            _fondArbres = new Background(arbres, SolY - arbres.Height * EchelleArbres, 0.5f, Largeur, EchelleArbres);
        }

        Window.Title = _donneesJeu._Titre;
        //police partager avec les scenes
        // [MODIF] AVANT : _font = Content.Load<SpriteFont>("Fonts/GameFont");  (sans protection)
        // APRES : meme chargement dans un try/catch, comme ChargerImage au-dessus.
        // POURQUOI : si Fonts/GameFont n'est pas dans Content.mgcb, Load lance ContentLoadException.
        // Le jeu est WinExe : aucun message, la fenetre se ferme. Avec le try/catch _font vaut null
        // et les scenes (MenuScene, Scene.EcrireCentre...) n'ecrivent simplement pas de texte.
        // Le VRAI correctif est d'ajouter la police dans Content.mgcb (voir explications).
        try
        {
            _font = Content.Load<SpriteFont>("Fonts/GameFont");
        }
        catch
        {
            _font = null;
            Console.WriteLine("[POLICE MANQUANTE] Fonts/GameFont");
        }
        //les textures sont chargees donc  on peut creer le joueur et le niveau
        Recommencer();
        //il demarre sur le menu et La course reste preparer par Recommencer() elle demarre quand le menu appelle LancerCourse()
        _sceneManager.ChangeScene(new MenuScene(this));
    }

    //<summary>
    //reinitialise et remplit les listes dobstacles et doffres selon les donnees xml
    //</summary>
    private void CreerNiveau()
    {
        _obstacles.Clear();
        _offres.Clear();

        Rectangle sourceLivre = new Rectangle(99, 328, 839, 431);
        Rectangle sourceEnveloppe = new Rectangle(209, 127, 1041, 619);
        Rectangle? sourceBug = null;
        if (_bug != null && _bug.Width > 200)
            sourceBug = new Rectangle(291, 129, 284, 214);

        List<JeuData.Obstacle> obstaclesXml = _course._Obstacles?.listeObstacle;
        if (obstaclesXml != null && obstaclesXml.Count > 0)
        {
            int nbObstacles = 12;
            for (int i = 0; i < nbObstacles; i++)
            {
                JeuData.Obstacle.TypeObstacle type = obstaclesXml[i % obstaclesXml.Count]._Type;
                bool estBug = (type == JeuData.Obstacle.TypeObstacle.BUG);
                int w = estBug ? 34 : 42;
                int h = estBug ? 28 : 44;

                Texture2D textureObs = estBug ? _bug : _book;
                Rectangle? sourceObs = estBug ? sourceBug : sourceLivre;

                // Position coin haut-gauche on a y=SolY-h cest pour poser lobstacle sur le sol
                float mondeX = 760 + i * 230 + (float)_hasard.NextDouble() * 50f;
                Obstacle obs = new Obstacle(textureObs, sourceObs, mondeX + 100 - w / 2f, SolY - h, w, h, type);
                obs.MondeX = mondeX;
                obs.Phase = (float)_hasard.NextDouble() * 6f;
                obs.DejaTouche = false;
                _obstacles.Add(obs);
            }
        }

        List<JeuData.Offre> offresXml = _course._Offres.listeOffre;
        for (int j = 0; j < offresXml.Count; j++)
        {
            string titre = offresXml[j]._Poste;
            float mondeX = 450 + j * 330 + (float)_hasard.NextDouble() * 40f;
            int baseY = HauteursOffres[j % HauteursOffres.Length];

            Offre offre = new Offre(_envelope, sourceEnveloppe, mondeX + 100 - 46 / 2f, baseY - 16, 46, 32, titre,
                offresXml[j]._IdO);
            offre.MondeX = mondeX;
            offre.BaseY = baseY;
            offre.EstCollectee = false;
            _offres.Add(offre);
        }
    }

    /// <summary>
    ///calcule le niveau de vitesse courant 1,2et3 en fonction doffres collectees
    /// </summary>
    private int Niveau()
    {
        if (_offresCollectees >= _course._SeuilVitesse3) return 3;
        if (_offresCollectees >= _course._SeuilVitesse2) return 2;
        return 1;
    }

    //<summary>
    //ret vrai si le bas de la boite de collision du joueur atteint le sol
    //</summary>
    private bool EstAuSol()
    {
        return _joueur.Bounds.Bottom >= SolY;
    }

    /// <summary>
    ///touches Escape R deplacement du joueur defilement collisions avec obstacles et des offres et conditions de victoire et defaite
    /// </summary>
    protected override void Update(GameTime gameTime)
    {
        KeyboardState clavier = Keyboard.GetState();
        if (clavier.IsKeyDown(Keys.Escape))
        {
            SauvegarderPartie(true);
            Exit();
        }

        //quand une scene est active donc le menu de epreuve2  c'est elle qui gere tout
        if (_sceneManager.CurrentScene != null)
        {
            Window.Title = _donneesJeu._Titre;
            _sceneManager.Update(gameTime);
            base.Update(gameTime);
            return;
        }

        //victoire de la course entree lance lepreuv avec une sauvegardation au moment de la victoire (SauvegarderPartie en fin dupdate)
        if (_victoire && clavier.IsKeyDown(Keys.Enter))
        {
            ChangeScene(new World1Trial2Scene(this));
            return;
        }

        if ((_victoire || _defaite) && clavier.IsKeyDown(Keys.R))
        {
            Recommencer();
            return;
        }

        if (_victoire || _defaite)
        {
            base.Update(gameTime);
            return;
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _temps += dt;
        int niveau = Niveau();
        _vitesse = VitessesNiveau[niveau];
        _joueur.Update(gameTime);
        _distance += _vitesse * dt;

        foreach (Obstacle obs in _obstacles)
        {
            obs.Update(gameTime, _distance, _temps, niveau);
        }

        foreach (Offre offre in _offres)
        {
            offre.Update(gameTime, _distance);
        }

        foreach (Obstacle obs in _obstacles)
        {
            if (!obs.DejaTouche && _joueur.Bounds.Intersects(obs.Bounds))
            {
                obs.DejaTouche = true;
                _vies = _vies - 1;
                _offresCollectees = Math.Max(0, _offresCollectees - 1);
                if (_offresIdO.Count > 0)
                {
                    _offresIdO.RemoveAt(_offresIdO.Count - 1);
                }

                if (_vies <= 0)
                {
                    _vies = 0;
                    _defaite = true;
                }

                break;
            }
        }

        foreach (Offre offre in _offres)
        {
            //une offre collectee passe EstCollectee et true IsActive=false et n'est plus testee
            if (!offre.EstCollectee && _joueur.Bounds.Intersects(offre.Bounds))
            {
                offre.EstCollectee = true;
                _offresCollectees++;
                if (!string.IsNullOrEmpty(offre.IdO))
                {
                    _offresIdO.Add(offre.IdO);
                }
            }
        }

        if (_fondBatiments != null)
        {
            _fondBatiments.Update(gameTime, _vitesse / 60f);
        }

        if (_fondArbres != null)
        {
            _fondArbres.Update(gameTime, _vitesse / 60f);
        }

        _solDecalage += _vitesse * dt;
        if (_solDecalage >= 150f)
        {
            _solDecalage -= 150f;
        }

        if (EstAuSol())
        {
            _tempsMarche += dt;
        }

        if (!_defaite && _distance >= DistanceFin)
        {
            _victoire = _offresCollectees >= _course._OffresMin;
            _defaite = !_victoire;
        }

        if (_victoire)
        {
            Window.Title = "VICTOIRE | Epreuve 01 validee (" + _offresCollectees +
                           " offres) | Entree : epreuve 2 | R pour rejouer";
        }
        else if (_defaite)
        {
            Window.Title =
                (_vies <= 0
                    ? "GAME OVER | plus de coeurs"
                    : "GAME OVER | il faut au moins " + _course._OffresMin + " offres") + " | R pour recommencer";
        }
        else
        {
            Window.Title = _donneesJeu._Titre + " | Vies " + _vies + " | Offres " + _offresCollectees + "/" +
                           _course._Offres.listeOffre.Count + "(" + "min" + _course._OffresMin + ")" + " | V" +
                           Niveau();
        }

        //on a ajouter ca pour garder les donner dun joueur pandant une partie donc on va sovgarder sont score et nbvies 
        SauvegarderPartie();
        base.Update(gameTime);
    }

    private void SauvegarderPartie(bool abandon = false)
    {
        if (!_victoire && !_defaite && !abandon)
            return;

        if (_partieSauvegardee)
            return;

        _partieSauvegardee = true;

        try
        {
            string dossierProjet = ObtenirDossierProjet();
            string cheminJoueur = Path.Combine(dossierProjet, "Resultats_Tests", "joueur_test.xml");

            XMLManager<JoueurData> joueurManager = new XMLManager<JoueurData>();
            JoueurData profil = File.Exists(cheminJoueur)
                ? joueurManager.Load(cheminJoueur)
                : new JoueurData { _IdJ = "01", _Pseudo = "Joueur" };

            string prochainIdP = (profil._Parties.listePartie.Count + 1).ToString("D2");
            JoueurData.Partie partie = new JoueurData.Partie
            {
                _IdP = prochainIdP,
                _Statut = abandon ? JoueurData.Partie.Statut.ABANDONNEE : JoueurData.Partie.Statut.TERMINEE,
                _Score = _offresCollectees * 100 + (_victoire ? _vies * 50 : 0),
                _Duree = (int)_temps
            };

            partie._Progression._EpreuveCourante = _course._IdE;
            partie._Progression._ViesRestantes = _vies;
            partie._Progression.listeOffreCollectee = new List<string>(_offresIdO);

            if (_victoire || _defaite)
            {
                JoueurData.Resultat resultat = new JoueurData.Resultat
                {
                    _Epreuve = _course._IdE,
                    _Reussie = _victoire,
                    _ViesPerdues = _donneesJeu._ViesInitiales - _vies,
                    _Erreurs = _donneesJeu._ViesInitiales - _vies,
                    _Duree = (int)_temps
                };
                partie.listeResultat.Add(resultat);
            }

            profil._Parties.listePartie.Add(partie);
            joueurManager.Save(cheminJoueur, profil);

            GenererExportsXslt(dossierProjet, cheminJoueur);
        }
        catch (Exception ex)
        {
            Console.WriteLine("[erreur de sauvegarde] " + ex.Message);
        }
    }

    //execute les 3 transformations XSLT demandees dans un dossier HTML a cote du code
    private static void GenererExportsXslt(string dossierProjet, string cheminJoueur)
    {
        string dossierHtml = Path.Combine(dossierProjet, "HTML");
        Directory.CreateDirectory(dossierHtml);

        string xslJoueur = Path.Combine(dossierProjet, "XSLT", "joueur.xsl");
        string xslHistorique = Path.Combine(dossierProjet, "XSLT", "historique.xsl");
        string xslHiscores = Path.Combine(dossierProjet, "XSLT", "hiscores.xsl");

        string htmlJoueur = Path.Combine(dossierHtml, "joueur.html");
        string historiqueXml = Path.Combine(dossierHtml, "historique.xml");
        string htmlHiscores = Path.Combine(dossierHtml, "hiscores.html");

        TransformerXslt(cheminJoueur, xslJoueur, htmlJoueur);
        TransformerXslt(cheminJoueur, xslHistorique, historiqueXml);
        TransformerXslt(historiqueXml, xslHiscores, htmlHiscores);
    }

    //methode utilitaire pour charger une feuille .xsl et transformer un fichier XML
    private static void TransformerXslt(string cheminEntree, string cheminXsl, string cheminSortie)
    {
        if (!File.Exists(cheminEntree) || !File.Exists(cheminXsl))
            return;

        XslCompiledTransform transform = new XslCompiledTransform();
        transform.Load(cheminXsl);
        transform.Transform(cheminEntree, cheminSortie);
    }

    /// <summary>
    ///dessine a lecran le ciel et les decors et le drapeau et les offres et les obstacles et le joueur et les coeurs et la barre de progression et lecran de fin
    /// </summary>
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        if (_sceneManager.CurrentScene != null)
        {
            // [MODIF] BUG CORRIGE (c'est lui qui fermait le jeu au menu) :
            // AVANT : ici on refaisait   GraphicsDevice.Clear(Color.Black);  _spriteBatch.Begin(...);
            //         alors que Begin(...) venait deja d'etre appele 2 lignes plus haut.
            //         MonoGame interdit deux Begin sans End entre les deux : InvalidOperationException
            //         des la premiere image du menu, et comme le jeu est WinExe la fenetre se ferme sans message.
            // APRES : on supprime ce 2e Clear/Begin ; le lot ouvert en haut de Draw sert aux scenes,
            //         qui dessinent elles-memes leur fond (Scene ne fait jamais Begin/End).
            _sceneManager.Draw(_spriteBatch);
            _spriteBatch.End();
            base.Draw(gameTime);
            return;
        }

        if (_sky != null)
        {
            _spriteBatch.Draw(_sky, new Rectangle(0, 0, Largeur, SolY), Color.White);
        }

        if (_fondBatiments != null)
        {
            _fondBatiments.Draw(_spriteBatch);
        }

        if (_fondArbres != null)
        {
            _fondArbres.Draw(_spriteBatch);
        }

        DessinerSol();
        float xDrapeau = DistanceFin - _distance + 100;
        if (_flag != null && xDrapeau > -100 && xDrapeau < Largeur + 100)
        {
            _spriteBatch.Draw(_flag, new Rectangle((int)xDrapeau, SolY - 130, 65, 130), Color.White);
        }

        //chaque sprite se dessine via Sprite.Draw les elements inactifs sont ignores
        foreach (Offre offre in _offres)
        {
            offre.Draw(_spriteBatch);
        }

        foreach (Obstacle obs in _obstacles)
        {
            obs.Draw(_spriteBatch);
        }

        DessinerChat();
        for (int i = 0; i < _donneesJeu._ViesInitiales; i++)
        {
            Texture2D coeur = i < _vies ? _heartFull : _heartEmpty;
            if (coeur != null)
            {
                _spriteBatch.Draw(coeur, new Rectangle(14 + i * 34, 8, 28, 28), Color.White);
            }
        }

        _spriteBatch.Draw(_pixel, new Rectangle(30, 486, 790, 8), Color.Black);
        _spriteBatch.Draw(_pixel,
            new Rectangle(30, 486, (int)(790 * MathHelper.Clamp(_distance / DistanceFin, 0f, 1f)), 8),
            Color.Gold);
        if (_victoire || _defaite)
        {
            Color fond = _victoire ? Color.DarkGreen : Color.DarkRed;
            _spriteBatch.Draw(_pixel, new Rectangle(150, 180, 550, 100), fond * 0.85f);
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    /// <summary>
    ///dessine la bande de sol et repete horizontalement la texture ground selon soldecalage
    /// </summary>
    private void DessinerSol()
    {
        _spriteBatch.Draw(_pixel, new Rectangle(0, SolY, Largeur, Hauteur - SolY), Color.SandyBrown);
        if (_ground == null)
        {
            return;
        }

        Rectangle? source = null;
        if (_ground.Width == 64)
        {
            source = new Rectangle(7, 8, 50, 44);
        }

        const int largeurTuile = 150;
        const int hauteurTuile = 132;

        for (int x = -(int)_solDecalage; x < Largeur; x += largeurTuile)
        {
            _spriteBatch.Draw(_ground, new Rectangle(x, SolY, largeurTuile, hauteurTuile), source, Color.White);
        }
    }

    /// <summary>
    ///dessine le personnage du joueur catwalk 
    /// </summary>
    private void DessinerChat()
    {
        if (_catWalk == null)
        {
            return;
        }

        _joueur.Draw(_spriteBatch);
    }

    /// <summary>
    ///reinitialise toutes les variables detat de partie et recree le joueur et regenere le niveau
    /// </summary>
    private void Recommencer()
    {
        _vies = _donneesJeu._ViesInitiales;
        _offresCollectees = 0;
        _vitesse = VitessesNiveau[1];
        _distance = 0f;
        _temps = 0f;
        _solDecalage = 0f;
        _tempsMarche = 0f;

        _victoire = false;
        _defaite = false;
        // ajouter pour sovgarder les donner du joueur 
        _partieSauvegardee = false;
        _offresIdO.Clear();
        //coin haut-gauche de la boite 22x34 posee sur SolY (380-34=346)
        _joueur = new Joueur(_catWalk, 100, SolY - 34, 22, 34, SolY);
        CreerNiveau();
    }

    // on a ajouter cette methpde pour que les classe de xml cree por les fichier de xslt serons sovgarder 
    private static string ObtenirDossierProjet()
    {
        string dir = AppContext.BaseDirectory;
        for (int i = 0; i < 4; i++)
        {
            DirectoryInfo parent = Directory.GetParent(dir);
            if (parent == null) break;
            dir = parent.FullName;
        }

        return dir;
    }

    /// <summary>
    /// change de scene des menu de lepreuve 2
    /// </summary>
    public void ChangeScene(Scene scene)
    {
        _sceneManager.ChangeScene(scene);
    }

    /// <summary>
    /// lance ou relance la course les scene disparet et on reinitialise la partie
    /// </summary>
    public void LancerCourse()
    {
        _sceneManager.ChangeScene(null); // null = la course (voir SceneManager)
        Recommencer();
    }
}
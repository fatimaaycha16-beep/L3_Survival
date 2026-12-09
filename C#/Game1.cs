using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace L3_Survival;

using L3_Survival.Core;
using L3_Survival.Scenes;
using L3_Survival.Models;

    /// <summary>
    /// Classe principale du jeu L3_Survival: orchestre la boucle MonoGame,
    /// recupere les regles depuis jeu.xml via XMLManager.cs et affiche le jeu
    /// </summary>
    public class Game1 : Game {
        
        // Gestionnaire des scènes du jeu.
        private readonly SceneManager _sceneManager = new SceneManager();
        
        
        // les methodes fournit par monogame on les a utiliser depuis game:
        // gere la fenetre (taille,plein ecran) et le peripherique graphique.
        private GraphicsDeviceManager _graphics;

        //permet de dessiner les textures/sprites par lot dans Draw().
        private SpriteBatch _spriteBatch;
        
        // tracer des rectangles pleins (barre de progression, fond fin de partie, sol de secours).
        private Texture2D _pixel;
        
        //represente le personnage joueur (position,saut, Bounds).
        private Joueur _joueur;
        
        //contient les donnees globales du jeu lues dans jeu.xml (_Titre, _ViesInitiales, listeMonde).
        private JeuData _donneesJeu;
        
        //contient les regles et listes specifiques a l'epreuve Course (_OffresMin, _SeuilVitesse2/3, _Offres, _Obstacles).
        private JeuData.Course _course;

        //contient les regles de l'epreuve 2 (temps par CV, nombre de CV, competences = ingredients).
        private JeuData.AtelierCV _atelierCV;

        //contient les regles de l'epreuve 3 (recruteur, vitesse de chute...).
        private JeuData.Entretien _entretien;

        //Texture du jeu:
        //Texture du ciel en arriere-plan.
        private Texture2D _sky;

        //Texture des obstacles de type "dossier"(pile de livres/dossiers).
        private Texture2D _book;

        //Texture des obstacles mobiles de type "bug".
        private Texture2D _bug;

        // Texture des enveloppes representant les offres a collecter.
        private Texture2D _envelope;

        //Texture du drapeau marquant la fin de la course (DistanceFin).
        private Texture2D _flag;

        //Texture d'un coeur plein (vie restante).
        private Texture2D _heartFull;

        //Texture d'un coeur vide (vie perdue).
        private Texture2D _heartEmpty;

        //Planche de sprites du chat (animation de marche).
        private Texture2D _catWalk;

        //DECORS DEFILANTS:
        //calque parallaxe des batiments (defilement lent).
        private Background _fondBatiments;

        //calque parallaxe des arbres (defilement intermediaire).
        private Background _fondArbres;

        // Texture du sol defilant au premier plan.
        private Texture2D _ground;

        //CONSTANTES D'ECRAN ET DE NIVEAU:
        // Largeur fixe de la fenetre en pixels.
        private const int Largeur = 1280;

        // Hauteur fixe de la fenetre en pixels.
        private const int Hauteur = 720;

        // Ordonnee Y du sol sur lequel marche et atterrit le joueur.
        private const int SolY = 380;

        // Distance totale a parcourir pour atteindre l'arrivee de la course.
        private const float DistanceFin = 3600f;

        // Facteur d'echelle applique au calque des arbres.
        private const float EchelleArbres = 0.95f;

        // Facteur d'echelle applique a la taille des obstacles "bug".
        private const float EchelleBug = 1.0f;

        // Vitesses de defilement associees a chaque palier (index 0 inutilise, 1=V1, 2=V2, 3=V3).
        private static readonly float[] VitessesNiveau = { 0f, 3.2f, 4.8f, 6.8f };

        // Hauteurs Y possibles pour placer les enveloppes/offres.
        private static readonly int[] HauteursOffres = { 310, 275, 245 };
        
         // les regles lie depuis le xmlmanager qui lie le xml :
         
         
         
         /// <summary>
         /// Permet de changer la scène actuellement affichée.
         /// </summary>
         public void ChangeScene(Scene nouvelleScene)
         {
             _sceneManager.ChangeScene(nouvelleScene);
         }

         /// <summary>
         /// Regles de la course lues dans jeu.xml (null si le XML n'a pas pu etre lu).
         /// Utilise par les scenes (ex : World1Trial1Scene).
         /// </summary>
         public JeuData.Course Course => _course;

         /// <summary>
         /// Nombre de vies au depart, lu dans jeu.xml (3 par defaut).
         /// </summary>
         public int ViesDepart => ViesInitiales;

         /// <summary>
         /// Regles de l'atelier CV (epreuve 2) lues dans jeu.xml (null si le XML n'a pas pu etre lu).
         /// </summary>
         public JeuData.AtelierCV AtelierCV => _atelierCV;

         /// <summary>
         /// Regles de l'entretien final (epreuve 3) lues dans jeu.xml (null si le XML n'a pas pu etre lu).
         /// </summary>
         public JeuData.Entretien Entretien => _entretien;

         /// <summary>
         /// Message d'erreur si jeu.xml n'a pas pu etre lu (null si tout va bien).
         /// </summary>
         public string ErreurXml { get; private set; }
         
         private int ViesInitiales {
             get {
                 if (_donneesJeu != null)
                     return _donneesJeu._ViesInitiales;
                 else
                     return 3; // Valeur par defaut si le XML n'est pas charge
             }
         }

         private int OffresMin {
             get {
                 if (_course != null)
                     return _course._OffresMin;
                 else
                     return 3;
             }
         }

         private int SeuilVitesse2 {
             get {
                 if (_course != null)
                     return _course._SeuilVitesse2;
                 else
                     return 3;
             }
         }

         private int SeuilVitesse3 {
             get {
                 if (_course != null)
                     return _course._SeuilVitesse3;
                 else
                     return 6;
             }
         }

         private int NbOffres {
             get {
                 // On verifie si _course existe et si la liste des offres n'est pas vide
                 if (_course != null && _course._Offres != null && _course._Offres.listeOffre != null && _course._Offres.listeOffre.Count > 0)
                     return _course._Offres.listeOffre.Count;
                 else
                     return 9; // Par defaut, on met 9
             }
         }

         private int NbObstacles{
             get{
                 if (_course != null && _course._Obstacles != null && _course._Obstacles.listeObstacle != null && _course._Obstacles.listeObstacle.Count > 0)
                     return _course._Obstacles.listeObstacle.Count;
                 else
                     return 14; // Par defaut on met 14
             }
         }

         private string TitreJeu{
             get{
                 // Si _donneesJeu existe et que le titre n'est pas vide
                 if (_donneesJeu != null && !string.IsNullOrWhiteSpace(_donneesJeu._Titre))
                     return _donneesJeu._Titre;
                 else
                     return "L3 Survival"; // Titre par defaut
             }
         }

        // etat courant de la partie:
        
        private int _vies;
        private int _offresCollectees;
        private float _vitesse;
        private float _distance;
        private int _tick;
        private int _invincibilite;
        private float _solDecalage;
        private int _tickMarche;
        private bool _victoire;
        private bool _defaite;
        private readonly Random _hasard = new Random();

        //listes d'objets du niveau:
        
        private readonly List<Obstacle> _obstacles = new();
        private readonly List<float> _obstaclesMondeX = new();
        private readonly List<float> _obstaclesPhase = new();
        private readonly List<bool> _obstaclesTouches = new();
        private readonly List<Offre> _offres = new();
        private readonly List<float> _offresMondeX = new();
        private readonly List<int> _offresBaseY = new();

        //<summary>
        //Constructeur de Game1: initialise GraphicsDeviceManager, la taille de fenetre,
        //le dossier Content et la visibilite du curseur souris.
        //</summary>
        public Game1(){
            _graphics = new GraphicsDeviceManager(this) { PreferredBackBufferWidth = Largeur, PreferredBackBufferHeight = Hauteur };

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        //<summary>
        //Parcourt les mondes et epreuves de JeuData pour recuperer la premiere epreuve Course.
        //</summary>
        private static JeuData.Course ExtraireCourse(JeuData jeu) {
            if (jeu == null || jeu.listeMonde == null) return null;
            foreach (JeuData.Monde monde in jeu.listeMonde) {
                if (monde == null || monde.listeEpreuve == null) continue;
                foreach (JeuData.Epreuve epreuve in monde.listeEpreuve) {
                    if (epreuve is JeuData.Course course) return course;
                }
            }
            return null;
        }

        //<summary>
        //Parcourt les mondes et epreuves de JeuData pour recuperer l'epreuve AtelierCV.
        //</summary>
        private static JeuData.AtelierCV ExtraireAtelierCV(JeuData jeu) {
            if (jeu == null || jeu.listeMonde == null) return null;
            foreach (JeuData.Monde monde in jeu.listeMonde) {
                if (monde == null || monde.listeEpreuve == null) continue;
                foreach (JeuData.Epreuve epreuve in monde.listeEpreuve) {
                    if (epreuve is JeuData.AtelierCV atelier) return atelier;
                }
            }
            return null;
        }

        //<summary>
        //Methode generique : parcourt les mondes et retourne la premiere epreuve du type T
        //(ex : ExtraireEpreuve<JeuData.Entretien>(jeu)). Retourne null si elle n'existe pas.
        //</summary>
        private static T ExtraireEpreuve<T>(JeuData jeu) where T : JeuData.Epreuve {
            if (jeu == null || jeu.listeMonde == null) return null;
            foreach (JeuData.Monde monde in jeu.listeMonde) {
                if (monde == null || monde.listeEpreuve == null) continue;
                foreach (JeuData.Epreuve epreuve in monde.listeEpreuve) {
                    if (epreuve is T trouvee) return trouvee;
                }
            }
            return null;
        }

        //<summary>
        //Initialise la partie: charge XML/jeu.xml via XMLManager.cs extrait la course
        //et lance Recommencer() pour preparer le joueur et le niveau.
        //</summary>
        protected override void Initialize() {
            string cheminXml = Path.Combine(AppContext.BaseDirectory, "XML", "jeu.xml");
            if (!File.Exists(cheminXml)) {
                ErreurXml = "Fichier introuvable : " + cheminXml;
                Console.WriteLine(ErreurXml);
            }
            else {
                try {
                    var xmlManager = new XMLManager<JeuData>();
                    _donneesJeu = xmlManager.Load(cheminXml);
                }
                catch (Exception ex) {
                    // on garde le message pour l'afficher et on l'ecrit dans erreur_xml.txt
                    ErreurXml = ex.Message;
                    if (ex.InnerException != null)
                        ErreurXml += " / " + ex.InnerException.Message;
                    File.WriteAllText("erreur_xml.txt", ex.ToString());
                    Console.WriteLine(ex);
                }
                _course = ExtraireCourse(_donneesJeu);
                _atelierCV = ExtraireAtelierCV(_donneesJeu);

                // test console (etape 2) : on verifie que l'atelier CV est bien lu
                Console.WriteLine(_atelierCV);

                _entretien = ExtraireEpreuve<JeuData.Entretien>(_donneesJeu);

                // test console (epreuve 3, etape 2) : on verifie que l'entretien est bien lu
                Console.WriteLine(_entretien);
                if (_entretien != null)
                    EpreuveEntretien.TestConsole(_entretien);

                // test console (etape 3) : on joue 2 CV sans graphique
                if (_atelierCV != null && _course != null)
                    EpreuveAtelierCV.TestConsole(_atelierCV, _course);
            }
            Recommencer();
            base.Initialize();
        }
        
        //<summary>
        //Charge une texture via Content.Load, ou a defaut depuis un fichier .png
        //avc conversion en alpha premultiplie.
        //</summary>
        private Texture2D ChargerImage(string nom) {
            try
            {
                return Content.Load<Texture2D>(nom);
            }catch{ }
            foreach (string racine in new[]
                     {
                         AppContext.BaseDirectory, Directory.GetCurrentDirectory()
                     }) {
                string dossier = Path.Combine(racine, "Content");
                
                if (!Directory.Exists(dossier)) continue;
                string[] trouves = Directory.GetFiles(dossier, nom + ".png", SearchOption.AllDirectories);
                
                if (trouves.Length > 0) {
                    using FileStream flux = File.OpenRead(trouves[0]);
                    Texture2D t = Texture2D.FromStream(GraphicsDevice, flux);
                    Color[] data = new Color[t.Width * t.Height];
                    t.GetData(data);
                    
                    for (int i = 0; i < data.Length; i++) data[i] = Color.FromNonPremultiplied(data[i].ToVector4());
                    t.SetData(data);
                    return t;
                    
                }
            }
            Console.WriteLine("[IMAGE MANQUANTE] " + nom);
            return null;
        }

        //<summary>
        //Charge les textures du jeu, cree la texture 1x1 _pixel, instancie les calques
        //Background et met a jour le titre de la fenetre.
        //</summary>
        protected override void LoadContent(){
            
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

            Texture2D batiments = ChargerImage("building_strip");
            Texture2D arbres = ChargerImage("tree_strip");
            _ground = ChargerImage("ground1");

            if (batiments != null)
                _fondBatiments = new Background(batiments, SolY - batiments.Height, 0.25f, Largeur);
            if (arbres != null)
                _fondArbres = new Background(arbres, SolY - arbres.Height * EchelleArbres, 0.5f, Largeur, EchelleArbres);

            Window.Title = TitreJeu;
            ChangeScene(new MenuScene(this));
        }
        // On démarre le jeu sur le menu principal.
      

        /// <summary>
        ///Reinitialise et remplit les listes d'obstacles et d'offres selon les donnees XML.
        /// </summary>
        private void CreerNiveau() {
            _obstacles.Clear();
            _obstaclesMondeX.Clear();
            _obstaclesPhase.Clear();
            _obstaclesTouches.Clear();
            _offres.Clear();
            _offresMondeX.Clear();
            _offresBaseY.Clear();

            List<JeuData.Obstacle> obstaclesXml = null;
            if (_course != null && _course._Obstacles != null)
                obstaclesXml = _course._Obstacles.listeObstacle;

            for (int i = 0; i < NbObstacles; i++) {
                bool estBug = (i % 2 == 1);
                if (obstaclesXml != null && i < obstaclesXml.Count) {
                    estBug = (obstaclesXml[i]._Type == JeuData.Obstacle.TypeObstacle.BUG);
                }

                int w = estBug ? (int)(34 * EchelleBug) : 42;
                int h = estBug ? (int)(28 * EchelleBug) : 44;

                _obstacles.Add(new Obstacle(0, SolY - h, w, h, estBug ? "bug" : "dossier"));
                _obstaclesMondeX.Add(760 + i * 230 + (float)_hasard.NextDouble() * 50f);
                _obstaclesPhase.Add((float)_hasard.NextDouble() * 6f);
                _obstaclesTouches.Add(false);
            }

            List<JeuData.Offre> offresXml = null;
            if (_course != null && _course._Offres != null)
                offresXml = _course._Offres.listeOffre;

            for (int i = 0; i < NbOffres; i++) {
                string titre = "Offre de stage";
                if (offresXml != null && i < offresXml.Count && !string.IsNullOrWhiteSpace(offresXml[i]._Poste)) {
                    titre = offresXml[i]._Poste;
                }

                _offres.Add(new Offre(0, 0, 46, 32, titre));
                _offresMondeX.Add(450 + i * 330 + (float)_hasard.NextDouble() * 40f);
                _offresBaseY.Add(HauteursOffres[i % 3]);
            }
        }
        /// <summary>
        /// Calcule le niveau de vitesse courant (1, 2 ou 3) en fonction des offres collectees.
        /// </summary>
        private int Niveau() {
            if (_offresCollectees >= SeuilVitesse3) return 3;
            if (_offresCollectees >= SeuilVitesse2) return 2;
            return 1;
        }

        /// <summary>
        /// Calcule la position ecran de chaque obstacle et de chaque offre selon la distance d.
        /// </summary>
        private void PlacerObjets(float d, int niveau) {
            for (int i = 0; i < _obstacles.Count; i++) {
                Obstacle obs = _obstacles[i];
                bool estBug = obs.TypeObstacle == "bug";
                float w = estBug ? (int)(34 * EchelleBug) : 42;
                float h = estBug ? (int)(28 * EchelleBug) : 44;

                float cx = _obstaclesMondeX[i] - d + 100;
                if (estBug)
                    cx += MathF.Sin(_tick * (0.03f + 0.02f * niveau) + _obstaclesPhase[i]) * 45f; 
                obs.Position = new Vector2(cx - w / 2f, SolY - h);
            }
            for (int i = 0; i < _offres.Count; i++) {
                float ox = _offresMondeX[i] - d + 100;
                float oy = _offresBaseY[i];

                _offres[i].Position = new Vector2(ox - 23, oy - 16);
            }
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
        ///
       
       protected override void Update(GameTime gameTime) { 
            KeyboardState clavier = Keyboard.GetState(); 
            
            if (_sceneManager.CurrentScene != null)
            {
                _sceneManager.Update(gameTime);
                base.Update(gameTime);
                return;
            }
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

            _tick++;
            int niveau = Niveau();
            _vitesse = VitessesNiveau[niveau];
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _joueur.Update(gameTime); 
            
            if (_invincibilite > 0) 
                _invincibilite--;

            _distance += _vitesse * dt * 60f;
            PlacerObjets(_distance, niveau); 
            
            for (int i = 0; i < _obstacles.Count; i++) { 
                if (!_obstaclesTouches[i] && _joueur.Bounds.Intersects(_obstacles[i].Bounds)) { 
                    _obstaclesTouches[i] = true;
                    _vies--;
                    _offresCollectees = Math.Max(0, _offresCollectees - 1);
                    _invincibilite = 30;

                    if (_vies <= 0) {
                        _vies = 0;
                        _defaite = true;
                    } 
                    break; 
                } 
            }
            PlacerObjets(_distance, Niveau()); 
            for (int i = 0; i < _offres.Count; i++) { 
                if (!_offres[i].EstCollectee && _joueur.Bounds.Intersects(_offres[i].Bounds)) { 
                    _offres[i].EstCollectee = true; 
                    _offresCollectees++; 
                } 
            } 
            if (_fondBatiments != null)
                _fondBatiments.Update(gameTime, _vitesse);
            if (_fondArbres != null)
                _fondArbres.Update(gameTime, _vitesse);
            _solDecalage = (_solDecalage + _vitesse * dt * 60f) % 150f; 
            
            if (EstAuSol()) 
                _tickMarche++; 
            if (!_defaite && _distance >= DistanceFin) { 
                _victoire = _offresCollectees >= OffresMin; 
                _defaite = !_victoire; 
            } 
            if (_victoire) 
                Window.Title = "VICTOIRE ! Epreuve 1 validee (" + _offresCollectees + " offres) - R pour rejouer";
            else if (_defaite) 
                Window.Title = (_vies <= 0 ? "GAME OVER - plus de coeurs" : "GAME OVER - il faut au moins " + OffresMin + " offres") + " - R pour recommencer";
            else 
                Window.Title = TitreJeu + " | Vies : " + _vies + " | Offres : " + _offresCollectees + "/" + NbOffres + " (min " + OffresMin + ") | V" + Niveau(); 
            base.Update(gameTime); 
       }
        /// <summary>
        /// Dessine a l'ecran le ciel, les decors, le drapeau, les offres, les obstacles,
        /// le joueur, les coeurs, la barre de progression et l'ecran de fin.
        /// </summary>
        protected override void Draw(GameTime gameTime){
            GraphicsDevice.Clear(new Color(0x9a, 0xd4, 0xee));
            
            if (_sceneManager.CurrentScene != null)
            {
                GraphicsDevice.Clear(Color.Black);
                _sceneManager.Draw(gameTime);
                base.Draw(gameTime);
                return;
            }
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            
            // Si une scène est active, elle gère elle-même son affichage.
           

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

            if (_envelope != null) {
                Rectangle sourceEnvelope = new Rectangle(209, 127, 1041, 619);
                foreach (Offre offre in _offres) {
                    if (!offre.EstCollectee)
                        _spriteBatch.Draw(_envelope, offre.Bounds, sourceEnvelope, Color.White);
                }
            }

            for (int k = 0; k < _obstacles.Count; k++) {
                Obstacle obs = _obstacles[k];
                Color couleur = Color.White;
                if (_obstaclesTouches[k])
                    couleur = Color.White * 0.45f;

                if (obs.TypeObstacle == "bug" && _bug != null) {
                    int saut = (_tick / 8) % 2 == 0 ? 0 : -2;
                    Rectangle r = obs.Bounds;
                    r.Y += saut;
                    Rectangle? sourceBug = null;
                    if (_bug.Width > 200)
                        sourceBug = new Rectangle(291, 129, 284, 214);
                    _spriteBatch.Draw(_bug, r, sourceBug, couleur);
                }
                else if (obs.TypeObstacle == "dossier" && _book != null){
                    Rectangle sourceBook = new Rectangle(99, 328, 839, 431);
                    _spriteBatch.Draw(_book, obs.Bounds, sourceBook, couleur);
                }
            }

            DessinerChat();

            for (int i = 0; i < ViesInitiales; i++) {
                Texture2D coeur = _heartEmpty;
                if (i < _vies)
                    coeur = _heartFull;
                if (coeur != null)
                    _spriteBatch.Draw(coeur, new Rectangle(14 + i * 34, 8, 28, 28), Color.White);
            }

            _spriteBatch.Draw(_pixel, new Rectangle(30, 486, 790, 8), Color.Black);
            _spriteBatch.Draw(_pixel,
                new Rectangle(30, 486, (int)(790 * MathHelper.Clamp(_distance / DistanceFin, 0f, 1f)), 8),
                new Color(0xff, 0xd2, 0x3f));

            if (_victoire || _defaite) {
                Color fond = new Color(90, 20, 20);
                if (_victoire)
                    fond = new Color(20, 80, 40);
                _spriteBatch.Draw(_pixel, new Rectangle(150, 180, 550, 100), fond * 0.85f);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        /// <summary>
        /// Dessine la bande de sol et repete horizontalement la texture _ground selon _solDecalage.
        /// </summary>
        private void DessinerSol() {
            _spriteBatch.Draw(_pixel, new Rectangle(0, SolY, Largeur, Hauteur - SolY), new Color(0xd9, 0xc9, 0xa3));

            if (_ground == null)
                return;

            Rectangle? source = null;
            if (_ground.Width == 64)
                source = new Rectangle(7, 8, 50, 44);
            const int largeurTuile = 150;
            const int hauteurTuile = 132;

            for (int x = -(int)_solDecalage; x < Largeur; x += largeurTuile)
                _spriteBatch.Draw(_ground, new Rectangle(x, SolY, largeurTuile, hauteurTuile), source, Color.White);
        }

        /// <summary>
        /// Dessine le personnage du joueur (_catWalk) avec son animation de marche au sol
        /// et la transparence pendant l'invincibilite.
        /// </summary>
        private void DessinerChat(){
            Rectangle b = _joueur.Bounds;
            Color couleurChat = Color.White;
            if (_invincibilite > 0)
                couleurChat = Color.White * 0.6f;

            if (_catWalk == null) {
                Color couleurSecours = Color.Blue;
                if (_invincibilite > 0)
                    couleurSecours = Color.Blue * 0.6f;
                _spriteBatch.Draw(_pixel, b, couleurSecours);
                return;
            }

            const int taille = 64;
            Rectangle dest = new Rectangle(b.Center.X - taille / 2, b.Bottom - taille, taille, taille);

            int nombreFrames = 4;
            int largeurFrame = _catWalk.Width / nombreFrames;
            int frame = 0;
            if (EstAuSol())
                frame = (_tickMarche / 8) % nombreFrames;

            Rectangle source = new Rectangle(frame * largeurFrame, 0, largeurFrame, _catWalk.Height);

            _spriteBatch.Draw(_catWalk, dest, source, couleurChat);
        }

        /// <summary>
        /// Reinitialise toutes les variables d'etat de partie, recree le joueur et regenere le niveau.
        /// </summary>
        private void Recommencer() {
            _vies = ViesInitiales;
            _offresCollectees = 0;
            _vitesse = VitessesNiveau[1];
            _distance = 0f;
            _tick = 0;
            _tickMarche = 0;
            _invincibilite = 0;
            _solDecalage = 0f;

            _victoire = false;
            _defaite = false;

            _joueur = new Joueur(89, SolY - 34, 22, 34, SolY);
            CreerNiveau();
        }
    }
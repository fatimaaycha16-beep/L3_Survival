using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    /// <summary>
    /// Monde 1 - Epreuve 1 : la course.
    /// Le decor defile vers la gauche, le chat saute par-dessus les obstacles
    /// et ramasse les offres. Logique reprise de l'ancienne version de Game1.
    /// </summary>
    public class World1Trial1Scene : Scene
    {
        // ECRAN ET NIVEAU
        private const int LargeurEcran = 1280;
        private const int HauteurEcran = 720;
        private const int SolY = 620;

        // Position X fixe du joueur a l'ecran (c'est le monde qui defile).
        private const int JoueurX = 150;

        // Vitesses de defilement par palier (index 0 inutilise, 1=V1, 2=V2, 3=V3).
        // (valeurs baissees pour rendre la course plus facile, avant : 3.2 / 4.8 / 6.8)
        private static readonly float[] VitessesNiveau = { 0f, 3.0f, 4.0f, 5.0f };

        // Hauteurs Y (centre) possibles pour les offres.
        private static readonly int[] HauteursOffres = { 580, 545, 505 };

        // Duree d'invincibilite apres un choc (en secondes).
        private const float DureeInvincibilite = 1.5f;

        // RESSOURCES
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private SpriteFont _font;

        private Texture2D _ciel;
        private Texture2D _sol;
        private Texture2D _chatCourse;
        private Texture2D _offreTexture;
        private Texture2D _dossierTexture;
        private Texture2D _bugTexture;
        private Texture2D _drapeau;
        private Texture2D _coeurPlein;
        private Texture2D _coeurVide;

        private Background _fondBatiments;
        private Background _fondArbres;

        // REGLES (lues dans jeu.xml via Game1, sinon valeurs par defaut)
        private int _viesInitiales = 3;
        private int _offresMin = 3;
        private int _seuilVitesse2 = 3;
        private int _seuilVitesse3 = 6;
        private int _nbOffres = 9;
        private int _nbObstacles = 14;
        private float _distanceFin;

        // ETAT DE LA PARTIE
        private Joueur _joueur;
        private int _vies;
        private int _offresCollectees;
        private float _vitesse;
        private float _distance;
        private float _temps;
        private float _invincibilite;
        private float _solDecalage;
        private float _tempsAnimation;
        private bool _victoire;
        private bool _defaite;
        private KeyboardState _ancienClavier;
        private readonly Random _hasard = new Random();

        // OBJETS DU NIVEAU (position X dans le monde + infos d'affichage)
        private readonly List<Obstacle> _obstacles = new();
        private readonly List<float> _obstaclesMondeX = new();
        private readonly List<float> _obstaclesPhase = new();
        private readonly List<bool> _obstaclesTouches = new();
        private readonly List<Offre> _offres = new();
        private readonly List<float> _offresMondeX = new();
        private readonly List<int> _offresY = new();

        public World1Trial1Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _font = Game.Content.Load<SpriteFont>("Fonts/GameFont");

            // Textures (les noms doivent correspondre a Content.mgcb)
            _chatCourse = Game.Content.Load<Texture2D>("Assets/Characters/ChatCourseDroite");
            _offreTexture = Game.Content.Load<Texture2D>("Assets/Objects/offre");
            _dossierTexture = Game.Content.Load<Texture2D>("Obstacle (2)");
            _bugTexture = Game.Content.Load<Texture2D>("bug");
            _ciel = Game.Content.Load<Texture2D>("sky1");
            _sol = Game.Content.Load<Texture2D>("ground1");
            _drapeau = Game.Content.Load<Texture2D>("finish_flag");
            _coeurPlein = Game.Content.Load<Texture2D>("icon_heart_full");
            _coeurVide = Game.Content.Load<Texture2D>("icon_heart_empty");

            // Decors en parallaxe
            Texture2D batiments = Game.Content.Load<Texture2D>("building_strip");
            Texture2D arbres = Game.Content.Load<Texture2D>("tree_strip");
            const float echelleBatiments = 1.5f;
            const float echelleArbres = 1.4f;
            _fondBatiments = new Background(batiments, SolY - batiments.Height * echelleBatiments,
                0.25f, LargeurEcran, echelleBatiments);
            _fondArbres = new Background(arbres, SolY - arbres.Height * echelleArbres,
                0.5f, LargeurEcran, echelleArbres);

            LireRegles();
            Recommencer();
        }

        /// <summary>
        /// Recupere les regles de la course depuis jeu.xml (charge par Game1).
        /// </summary>
        private void LireRegles()
        {
            _viesInitiales = Game.ViesDepart;

            JeuData.Course course = Game.Course;
            if (course == null)
                return;

            _offresMin = course._OffresMin;
            _seuilVitesse2 = course._SeuilVitesse2;
            _seuilVitesse3 = course._SeuilVitesse3;

            if (course._Offres?.listeOffre != null && course._Offres.listeOffre.Count > 0)
                _nbOffres = course._Offres.listeOffre.Count;

            if (course._Obstacles?.listeObstacle != null && course._Obstacles.listeObstacle.Count > 0)
                _nbObstacles = course._Obstacles.listeObstacle.Count;
        }

        /// <summary>
        /// Remet la partie a zero et regenere le niveau.
        /// </summary>
        private void Recommencer()
        {
            _vies = _viesInitiales;
            _offresCollectees = 0;
            _vitesse = VitessesNiveau[1];
            _distance = 0f;
            _temps = 0f;
            _invincibilite = 0f;
            _solDecalage = 0f;
            _tempsAnimation = 0f;
            _victoire = false;
            _defaite = false;

            // Boite de collision un peu plus etroite que le dessin du chat,
            // pour que les sauts restent faisables avec la gravite de Joueur.
            _joueur = new Joueur(JoueurX, SolY - 64, 40, 64, SolY);
            CreerNiveau();
        }

        /// <summary>
        /// Place les obstacles et les offres dans le monde (coordonnees X du monde).
        /// </summary>
        private void CreerNiveau()
        {
            _obstacles.Clear();
            _obstaclesMondeX.Clear();
            _obstaclesPhase.Clear();
            _obstaclesTouches.Clear();
            _offres.Clear();
            _offresMondeX.Clear();
            _offresY.Clear();

            List<JeuData.Obstacle> obstaclesXml = Game.Course?._Obstacles?.listeObstacle;

            float dernierX = 0f;

            for (int i = 0; i < _nbObstacles; i++)
            {
                bool estBug = i % 2 == 1;
                if (obstaclesXml != null && i < obstaclesXml.Count)
                    estBug = obstaclesXml[i]._Type == JeuData.Obstacle.TypeObstacle.BUG;

                int w = estBug ? 51 : 56;
                int h = estBug ? 42 : 52;

                _obstacles.Add(new Obstacle(0, SolY - h, w, h, estBug ? "bug" : "dossier"));
                float x = 1100 + i * 420 + (float)_hasard.NextDouble() * 75f;
                _obstaclesMondeX.Add(x);
                _obstaclesPhase.Add((float)_hasard.NextDouble() * 6f);
                _obstaclesTouches.Add(false);
                dernierX = Math.Max(dernierX, x);
            }

            List<JeuData.Offre> offresXml = Game.Course?._Offres?.listeOffre;

            for (int i = 0; i < _nbOffres; i++)
            {
                string titre = "Offre de stage";
                if (offresXml != null && i < offresXml.Count && !string.IsNullOrWhiteSpace(offresXml[i]._Poste))
                    titre = offresXml[i]._Poste;

                _offres.Add(new Offre(0, 0, 60, 38, titre));
                float x = 700 + i * 495 + (float)_hasard.NextDouble() * 60f;
                _offresMondeX.Add(x);
                _offresY.Add(HauteursOffres[i % HauteursOffres.Length]);
                dernierX = Math.Max(dernierX, x);
            }

            // L'arrivee se trouve un peu apres le dernier objet.
            _distanceFin = dernierX + 400f;
        }

        /// <summary>
        /// Palier de vitesse (1, 2 ou 3) selon le nombre d'offres ramassees.
        /// </summary>
        private int Niveau()
        {
            if (_offresCollectees >= _seuilVitesse3) return 3;
            if (_offresCollectees >= _seuilVitesse2) return 2;
            return 1;
        }

        /// <summary>
        /// Convertit la position "monde" de chaque objet en position a l'ecran.
        /// </summary>
        private void PlacerObjets(int niveau)
        {
            for (int i = 0; i < _obstacles.Count; i++)
            {
                Obstacle obs = _obstacles[i];
                float x = _obstaclesMondeX[i] - _distance + JoueurX;

                // Les bugs se baladent de gauche a droite.
                if (obs.TypeObstacle == "bug")
                    x += MathF.Sin(_temps * (1.8f + 1.2f * niveau) + _obstaclesPhase[i]) * 35f;

                obs.Position = new Vector2(x - obs.Width / 2f, SolY - obs.Height);
            }

            for (int i = 0; i < _offres.Count; i++)
            {
                Offre offre = _offres[i];
                float x = _offresMondeX[i] - _distance + JoueurX;
                offre.Position = new Vector2(x - offre.Width / 2f, _offresY[i] - offre.Height / 2f);
            }
        }

        private bool Appui(KeyboardState clavier, Keys touche)
        {
            return clavier.IsKeyDown(touche) && _ancienClavier.IsKeyUp(touche);
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Echap : retour au menu principal.
            if (Appui(clavier, Keys.Escape))
            {
                _ancienClavier = clavier;
                Game.ChangeScene(new MenuScene(Game));
                return;
            }

            // RACCOURCI DE TEST : F2 = epreuve reussie directement
            // (pratique pour travailler sur l'epreuve 2, a retirer pour le rendu final)
            if (Appui(clavier, Keys.F2))
            {
                Game.ChangeScene(new VictoryScene(Game, _nbOffres, _nbOffres));
                return;
            }

            // Partie terminee : R pour rejouer.
            if (_victoire || _defaite)
            {
                if (Appui(clavier, Keys.R))
                    Recommencer();
                _ancienClavier = clavier;
                return;
            }

            _temps += dt;
            int niveau = Niveau();
            _vitesse = VitessesNiveau[niveau];

            _joueur.Update(gameTime);

            if (_invincibilite > 0f)
                _invincibilite -= dt;

            // Le monde avance (meme formule que l'ancienne version : vitesse * 60 px/s).
            _distance += _vitesse * dt * 60f;
            PlacerObjets(niveau);

            // Collisions avec les obstacles : -1 vie et -1 offre.
            for (int i = 0; i < _obstacles.Count; i++)
            {
                if (_obstaclesTouches[i] || _invincibilite > 0f)
                    continue;

                if (_joueur.Touche(_obstacles[i]))
                {
                    _obstaclesTouches[i] = true;
                    _vies--;
                    _invincibilite = DureeInvincibilite;

                    if (_vies <= 0)
                    {
                        // Plus de vies : si le joueur a deja assez d'offres,
                        // il gagne quand meme l'epreuve (on ne lui retire pas d'offre).
                        _vies = 0;
                        if (_offresCollectees >= _offresMin)
                            _victoire = true;
                        else
                            _defaite = true;
                    }
                    else
                    {
                        // Il lui reste des vies : le choc fait perdre une offre.
                        _offresCollectees = Math.Max(0, _offresCollectees - 1);
                    }
                    break;
                }
            }

            // Ramassage des offres.
            foreach (Offre offre in _offres)
            {
                if (!offre.EstCollectee && _joueur.Touche(offre))
                {
                    offre.EstCollectee = true;
                    _offresCollectees++;
                }
            }

            // Decors.
            _fondBatiments.Update(gameTime, _vitesse);
            _fondArbres.Update(gameTime, _vitesse);
            _solDecalage = (_solDecalage + _vitesse * dt * 60f) % 150f;

            if (_joueur.Bounds.Bottom >= SolY)
                _tempsAnimation += dt * (0.8f + 0.25f * niveau);

            // Arrivee : victoire si assez d'offres.
            if (!_defaite && _distance >= _distanceFin)
            {
                _victoire = _offresCollectees >= _offresMin;
                _defaite = !_victoire;
            }

            // Epreuve reussie : on passe a l'ecran de felicitations.
            if (_victoire)
            {
                Game.ChangeScene(new VictoryScene(Game, _offresCollectees, _nbOffres));
                return;
            }

            _ancienClavier = clavier;
        }

        public override void Draw(GameTime gameTime)
        {
            Game.GraphicsDevice.Clear(new Color(0x9a, 0xd4, 0xee));
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // Ciel, batiments, arbres, sol
            _spriteBatch.Draw(_ciel, new Rectangle(0, 0, LargeurEcran, SolY), Color.White);
            _fondBatiments.Draw(_spriteBatch);
            _fondArbres.Draw(_spriteBatch);
            DessinerSol();

            // Drapeau d'arrivee
            float xDrapeau = _distanceFin - _distance + JoueurX;
            if (xDrapeau > -100 && xDrapeau < LargeurEcran + 100)
                _spriteBatch.Draw(_drapeau, new Rectangle((int)xDrapeau, SolY - 190, 95, 190), Color.White);

            // Offres
            foreach (Offre offre in _offres)
            {
                if (!offre.EstCollectee)
                    _spriteBatch.Draw(_offreTexture, offre.Bounds, Color.White);
            }

            // Obstacles (plus transparents une fois touches)
            for (int i = 0; i < _obstacles.Count; i++)
            {
                Obstacle obs = _obstacles[i];
                Color couleur = _obstaclesTouches[i] ? Color.White * 0.45f : Color.White;

                if (obs.TypeObstacle == "bug")
                {
                    Rectangle r = obs.Bounds;
                    r.Y += ((int)(_temps * 8) % 2 == 0) ? 0 : -3; // petit sautillement
                    Rectangle? source = _bugTexture.Width > 200 ? new Rectangle(291, 129, 284, 214) : null;
                    _spriteBatch.Draw(_bugTexture, r, source, couleur);
                }
                else
                {
                    _spriteBatch.Draw(_dossierTexture, obs.Bounds, new Rectangle(99, 328, 839, 431), couleur);
                }
            }

            DessinerChat();
            DessinerInterface();

            _spriteBatch.End();
        }

        /// <summary>
        /// Bande de sol qui defile.
        /// </summary>
        private void DessinerSol()
        {
            _spriteBatch.Draw(_pixel, new Rectangle(0, SolY, LargeurEcran, HauteurEcran - SolY),
                new Color(0xd9, 0xc9, 0xa3));

            Rectangle? source = _sol.Width == 64 ? new Rectangle(7, 8, 50, 44) : null;
            const int largeurTuile = 150;
            int hauteurTuile = HauteurEcran - SolY;

            for (int x = -(int)_solDecalage; x < LargeurEcran; x += largeurTuile)
                _spriteBatch.Draw(_sol, new Rectangle(x, SolY, largeurTuile, hauteurTuile), source, Color.White);
        }

        /// <summary>
        /// Chat anime (6 images dans ChatCourseDroite.png), transparent pendant l'invincibilite.
        /// </summary>
        private void DessinerChat()
        {
            const int nombreFrames = 6;
            int largeurFrame = _chatCourse.Width / nombreFrames;

            // On ne garde que la bande verticale ou se trouve le chat dans l'image.
            const int hautSource = 210;
            const int hauteurSource = 310;

            int frame = (int)(_tempsAnimation * 12f) % nombreFrames;
            if (_joueur.Bounds.Bottom < SolY)
                frame = 2; // image fixe pendant le saut

            Rectangle source = new Rectangle(frame * largeurFrame, hautSource, largeurFrame, hauteurSource);

            Rectangle b = _joueur.Bounds;
            int largeur = 110;
            int hauteur = largeur * hauteurSource / largeurFrame;
            Rectangle dest = new Rectangle(b.Center.X - largeur / 2, b.Bottom - hauteur + 4, largeur, hauteur);

            Color couleur = Color.White;
            if (_invincibilite > 0f && (int)(_invincibilite * 20) % 2 == 0)
                couleur = Color.White * 0.4f;

            _spriteBatch.Draw(_chatCourse, dest, source, couleur);
        }

        /// <summary>
        /// Coeurs, compteur d'offres, barre de progression et ecran de fin.
        /// </summary>
        private void DessinerInterface()
        {
            for (int i = 0; i < _viesInitiales; i++)
            {
                Texture2D coeur = i < _vies ? _coeurPlein : _coeurVide;
                _spriteBatch.Draw(coeur, new Rectangle(20 + i * 48, 16, 40, 40), Color.White);
            }

            string texte = "Offres : " + _offresCollectees + " / " + _nbOffres +
                           "  (min " + _offresMin + ")    Vitesse V" + Niveau();
            _spriteBatch.DrawString(_font, texte, new Vector2(190, 24), Color.Black);

            // Barre de progression
            _spriteBatch.Draw(_pixel, new Rectangle(40, 700, 1200, 10), Color.Black);
            float progression = MathHelper.Clamp(_distance / _distanceFin, 0f, 1f);
            _spriteBatch.Draw(_pixel, new Rectangle(40, 700, (int)(1200 * progression), 10),
                new Color(0xff, 0xd2, 0x3f));

            if (_victoire || _defaite)
            {
                Color fond = _victoire ? new Color(20, 80, 40) : new Color(90, 20, 20);
                Rectangle cadre = new Rectangle(290, 250, 700, 170);
                _spriteBatch.Draw(_pixel, cadre, fond * 0.85f);

                string titre;
                if (_victoire)
                    titre = "VICTOIRE ! Epreuve 1 validee";
                else if (_vies <= 0)
                    titre = "GAME OVER : plus de vies";
                else
                    titre = "GAME OVER : il faut au moins " + _offresMin + " offres";

                string aide = "R : rejouer     Echap : menu";

                Vector2 tailleTitre = _font.MeasureString(titre);
                Vector2 tailleAide = _font.MeasureString(aide);
                _spriteBatch.DrawString(_font, titre,
                    new Vector2(cadre.Center.X - tailleTitre.X / 2, cadre.Y + 45), Color.White);
                _spriteBatch.DrawString(_font, aide,
                    new Vector2(cadre.Center.X - tailleAide.X / 2, cadre.Y + 105), Color.White);
            }
        }

        public override void Dispose()
        {
            // Les textures chargees par Content.Load sont partagees et gerees par le
            // ContentManager : on ne les libere pas ici, sinon la scene planterait
            // au deuxieme lancement.
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
        }
    }
}

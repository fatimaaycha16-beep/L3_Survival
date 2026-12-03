using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace L3_Survival
{
    public class Game1 : Game
    {
        // ================= RÉGLAGES (tu peux modifier ces valeurs) =================
        private const int LargeurEcran = 800;
        private const int HauteurEcran = 480;
        private const int SolY = 400;                 // hauteur du sol
        private const int ViesMax = 3;                // 3 cœurs maximum

        private const float HauteurBatiments = 150f;  // plus petit = plus loin
        private const float EspaceEntreBatiments = 120f;
        private const float VitesseCiel = 0.3f;
        private const float VitesseBatiments = 1f;
        private const float VitesseSol = 5f;
        private const float MultiplicateurMax = 2.5f;
        // ===========================================================================

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Joueur joueur;
        private Texture2D pixel;
        private Texture2D texCoeur;

        private Texture2D texSky;
        private Texture2D texBuilding;
        private Texture2D texGround;
        private Texture2D texObstacle;
        private Texture2D texEnvelope;

        private Background fondSky;
        private Background fondBuilding;
        private Background fondGround;

        private readonly List<Obstacle> obstacles = new();
        private readonly List<Offre> offres = new();
        private readonly Random rng = new();

        private int vies = ViesMax;
        private int viesDepart = ViesMax;
        private int scoreOffres = 0;
        private float multiplicateurVitesse = 1f;
        private bool gameOver = false;

        private string titreJeu = "L3 Survival";
        private string nomMonde = "Monde 1";
        private string nomEpreuve = "Course";

        // Dessin d'un cœur en pixel art (X = pixel plein)
        private static readonly string[] MotifCoeur =
        {
            ".XX...XX.",
            "XXXX.XXXX",
            "XXXXXXXXX",
            "XXXXXXXXX",
            ".XXXXXXX.",
            "..XXXXX..",
            "...XXX...",
            "....X...."
        };

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = LargeurEcran;
            graphics.PreferredBackBufferHeight = HauteurEcran;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            CreerElements();
            base.Initialize();
        }

        // Crée (ou recrée) le joueur, les obstacles et les offres
        private void CreerElements()
        {
            joueur = new Joueur(100, SolY - 40, 40, 40, SolY);

            obstacles.Clear();
            obstacles.Add(new Obstacle(550, SolY - 45, 55, 45, "dossier"));
            obstacles.Add(new Obstacle(950, SolY - 45, 55, 45, "bug"));

            offres.Clear();
            offres.Add(new Offre(350, SolY - 95, 45, 35, "Offre MIAGE"));
            offres.Add(new Offre(750, SolY - 120, 45, 35, "Alternance"));
        }

        private void Reinitialiser()
        {
            vies = viesDepart;
            scoreOffres = 0;
            multiplicateurVitesse = 1f;
            gameOver = false;
            CreerElements();
            MettreAJourTitre();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            ChargerInfosXml();

            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            texCoeur = CreerTextureCoeur();

            texSky = Content.Load<Texture2D>("sky1");
            texBuilding = Content.Load<Texture2D>("building");
            texGround = Content.Load<Texture2D>("ground");
            texObstacle = Content.Load<Texture2D>("Obstacle (2)");
            texEnvelope = Content.Load<Texture2D>("envelope");

            // Ciel : l'image entière est ajustée à la hauteur de la fenêtre
            float echelleCiel = HauteurEcran / (float)texSky.Height;
            fondSky = new Background(texSky, 0f, VitesseCiel, echelleCiel, LargeurEcran);

            // Bâtiments : plus petits, espacés, légèrement bleutés et lents = effet de distance
            float echelleBatiments = HauteurBatiments / texBuilding.Height;
            float posYBatiments = SolY - HauteurBatiments + 6f;
            fondBuilding = new Background(
                texBuilding, posYBatiments, VitesseBatiments, echelleBatiments, LargeurEcran,
                espacement: EspaceEntreBatiments,
                couleur: new Color(205, 215, 235));

            // Sol : l'image est ajustée à la hauteur disponible sous la ligne de sol
            float echelleSol = (HauteurEcran - SolY) / (float)texGround.Height;
            fondGround = new Background(texGround, SolY, VitesseSol, echelleSol, LargeurEcran);
        }

        private Texture2D CreerTextureCoeur()
        {
            int largeur = MotifCoeur[0].Length;
            int hauteur = MotifCoeur.Length;
            var texture = new Texture2D(GraphicsDevice, largeur, hauteur);
            var donnees = new Color[largeur * hauteur];

            for (int y = 0; y < hauteur; y++)
                for (int x = 0; x < largeur; x++)
                    donnees[y * largeur + x] = MotifCoeur[y][x] == 'X' ? Color.White : Color.Transparent;

            texture.SetData(donnees);
            return texture;
        }

        private void ChargerInfosXml()
        {
            string cheminXML = Path.Combine(AppContext.BaseDirectory, "XML", "jeu.xml");
            if (!File.Exists(cheminXML))
            {
                MettreAJourTitre();
                return;
            }

            XmlDocument document = new XmlDocument();
            document.Load(cheminXML);

            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("j", "http://www.univ-grenoble-alpes.fr/l3miage/jeu");

            titreJeu = document.SelectSingleNode("/j:jeu/j:titre", ns)?.InnerText ?? titreJeu;
            nomMonde = document.SelectSingleNode("/j:jeu/j:monde[1]/j:nomM", ns)?.InnerText ?? nomMonde;
            nomEpreuve = document.SelectSingleNode("/j:jeu/j:monde[1]/j:epreuve[1]/j:nomE", ns)?.InnerText ?? nomEpreuve;

            string viesXml = document.SelectSingleNode("/j:jeu/j:viesInitiales", ns)?.InnerText;
            if (int.TryParse(viesXml, out int v))
                vies = Math.Clamp(v, 1, ViesMax);   // jamais plus de 3 cœurs

            viesDepart = vies;
            MettreAJourTitre();
        }

        private void MettreAJourTitre()
        {
            string fin = gameOver ? " | GAME OVER - appuie sur R pour rejouer" : "";
            Window.Title = $"{titreJeu} | {nomMonde} | {nomEpreuve} | Vies: {vies}/{ViesMax} | Offres: {scoreOffres}{fin}";
        }

        protected override void Update(GameTime gameTime)
        {
            var clavier = Keyboard.GetState();

            if (clavier.IsKeyDown(Keys.Escape))
                Exit();

            // Partie terminée : on attend R pour recommencer
            if (gameOver)
            {
                if (clavier.IsKeyDown(Keys.R))
                    Reinitialiser();

                base.Update(gameTime);
                return;
            }

            fondSky?.Update(gameTime, multiplicateurVitesse);
            fondBuilding?.Update(gameTime, multiplicateurVitesse);
            fondGround?.Update(gameTime, multiplicateurVitesse);

            joueur?.Update(gameTime);

            float vitesseDefilement = 4f * multiplicateurVitesse;

            foreach (var obs in obstacles)
            {
                obs.Update(gameTime, vitesseDefilement);

                if (joueur.Bounds.Intersects(obs.Bounds))
                {
                    // Le joueur perd un cœur, l'obstacle repart à droite
                    vies = Math.Max(0, vies - 1);
                    obs.Position.X = LargeurEcran + rng.Next(150, 450);

                    if (vies == 0)
                        gameOver = true;

                    MettreAJourTitre();
                }
                else if (obs.Position.X < -obs.Width)
                {
                    obs.Position.X = LargeurEcran + rng.Next(150, 450);
                }
            }

            foreach (var offre in offres)
            {
                offre.Update(gameTime, vitesseDefilement);

                if (!offre.EstCollectee && joueur.Bounds.Intersects(offre.Bounds))
                {
                    offre.EstCollectee = true;
                    scoreOffres++;
                    multiplicateurVitesse = Math.Min(multiplicateurVitesse + 0.1f, MultiplicateurMax);
                    MettreAJourTitre();
                }
                else if (offre.Position.X < -offre.Width)
                {
                    // L'offre sort de l'écran : elle revient à droite, à une hauteur au hasard
                    offre.EstCollectee = false;
                    offre.Position.X = LargeurEcran + rng.Next(200, 500);
                    offre.Position.Y = rng.Next(2) == 0 ? SolY - 95 : SolY - 120;
                }
            }

            base.Update(gameTime);
        }

        // Dessine une rangée de cœurs : les premiers sont rouges (vies restantes), les autres gris (vies perdues)
        private void DessinerCoeurs(int x, int y, int taille, int espace)
        {
            int largeur = MotifCoeur[0].Length * taille;
            int hauteur = MotifCoeur.Length * taille;

            for (int i = 0; i < ViesMax; i++)
            {
                Color couleur = i < vies ? new Color(220, 40, 60) : new Color(70, 70, 70) * 0.8f;
                spriteBatch.Draw(texCoeur, new Rectangle(x + i * (largeur + espace), y, largeur, hauteur), couleur);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            fondSky?.Draw(spriteBatch);
            fondBuilding?.Draw(spriteBatch);

            // Terre de base sous la ligne de sol (au cas où l'image du sol ne la couvre pas entièrement)
            spriteBatch.Draw(pixel, new Rectangle(0, SolY, LargeurEcran, HauteurEcran - SolY), new Color(120, 85, 50));
            fondGround?.Draw(spriteBatch);

            foreach (var offre in offres)
            {
                if (!offre.EstCollectee)
                    spriteBatch.Draw(texEnvelope, offre.Bounds, Color.White);
            }

            foreach (var obs in obstacles)
                spriteBatch.Draw(texObstacle, obs.Bounds, Color.White);

            spriteBatch.Draw(pixel, joueur.Bounds, Color.Blue);

            // Interface : les cœurs en haut à gauche
            DessinerCoeurs(12, 12, 4, 6);

            // Fin de partie : écran assombri avec les 3 cœurs vides au centre
            if (gameOver)
            {
                spriteBatch.Draw(pixel, new Rectangle(0, 0, LargeurEcran, HauteurEcran), Color.Black * 0.6f);
                DessinerCoeurs(276, 208, 8, 16);
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
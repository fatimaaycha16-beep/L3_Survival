using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace L3_Survival
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Joueur joueur;
        private Texture2D pixel;

        // Images
        private Texture2D sky;
        private Texture2D book;
        private Texture2D bug;
        private Texture2D envelope;
        private Texture2D flag;
        private Texture2D heartFull;
        private Texture2D heartEmpty;
        private Texture2D catWalk;

        // D�cor qui d�file (ta classe Background)
        private Background fondBatiments;
        private Background fondArbres;
        private Texture2D ground;

        // ===== Dimensions et r�gles du jeu =====
        private const int Largeur = 850;
        private const int Hauteur = 500;
        private const int SolY = 380;
        private const float DistanceFin = 3600f;

        private int OffresMin = 3;
        private int NbOffres = 9;
        private int NbObstacles = 14;

        private int seuilVitesse2 = 3;
        private int seuilVitesse3 = 6;

        private JeuXml donneesJeu;

        private const float EchelleArbres = 0.95f;
        private const float EchelleBug = 1.0f;

        // vitesse selon le niveau V1 / V2 / V3 (case 0 inutilis�e)
        private static readonly float[] VitessesNiveau = { 0f, 3.2f, 4.8f, 6.8f };

        private static readonly int[] HauteursOffres = { 310, 275, 245 };

        private static readonly string[] Postes =
            { "Dev Web", "Data", "Cyber", "Dev Java", "Cloud", "Mobile", "IA", "DevOps", "Admin BDD" };

        // ===== �tat de la partie =====
        private int vies = 3;
        private int offresCollectees = 0;
        private float vitesse = 3.2f;
        private float distance = 0f;
        private int tick = 0;
        private int invincibilite = 0;
        private float solDecalage = 0f;
        private int tickMarche = 0;
        private int basPrecedent = SolY;

        private bool victoire = false;
        private bool defaite = false;

        private readonly Random hasard = new Random();

        // Objets du niveau + leur position dans le monde
        private readonly List<Obstacle> obstacles = new();
        private readonly List<float> obstaclesMondeX = new();
        private readonly List<float> obstaclesPhase = new();
        private readonly List<bool> obstaclesTouches = new();
        private readonly List<Offre> offres = new();
        private readonly List<float> offresMondeX = new();
        private readonly List<int> offresBaseY = new();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = Largeur;
            graphics.PreferredBackBufferHeight = Hauteur;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            string cheminXML = Path.Combine(
                AppContext.BaseDirectory,
                "XML",
                "jeu.xml"
            );

            donneesJeu = JeuXml.Charger(cheminXML);

            vies = int.Parse(donneesJeu.LireValeur("viesInitiales"));

            
            OffresMin = donneesJeu.LireDansCourse("offresMin", 3);
            NbOffres = donneesJeu.NombreOffres();

            seuilVitesse2 = donneesJeu.LireDansCourse("seuilVitesse2", 3);
            seuilVitesse3 = donneesJeu.LireDansCourse("seuilVitesse3", 6);

            joueur = new Joueur(89, SolY - 34, 22, 34, SolY);

            CreerNiveau();

            base.Initialize();
        }

        // Charge une image : d'abord avec MGCB (Content.Load), sinon le PNG directement.
        // Si elle est introuvable, on l'�crit dans le terminal.
        private Texture2D ChargerImage(string nom)
        {
            try
            {
                return Content.Load<Texture2D>(nom);
            }
            catch
            {
                // plan B : PNG direct
            }

            foreach (string racine in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                string dossier = Path.Combine(racine, "Content");
                if (!Directory.Exists(dossier))
                    continue;

                string[] trouves = Directory.GetFiles(dossier, nom + ".png", SearchOption.AllDirectories);
                if (trouves.Length > 0)
                {
                    using FileStream flux = File.OpenRead(trouves[0]);
                    Texture2D t = Texture2D.FromStream(GraphicsDevice, flux);

                    // FromStream ne "premultiplie" pas : on le fait pour �viter les contours sombres
                    Color[] data = new Color[t.Width * t.Height];
                    t.GetData(data);
                    for (int i = 0; i < data.Length; i++)
                        data[i] = Color.FromNonPremultiplied(data[i].ToVector4());
                    t.SetData(data);

                    return t;
                }
            }

            Console.WriteLine("[IMAGE MANQUANTE] " + nom);
            return null;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            sky = ChargerImage("sky1");
            book = ChargerImage("Obstacle (2)");
            bug = ChargerImage("bug");
            envelope = ChargerImage("envelope");
            flag = ChargerImage("finish_flag");
            heartFull = ChargerImage("icon_heart_full");
            heartEmpty = ChargerImage("icon_heart_empty");
            catWalk = ChargerImage("cat_walk_side");

            Texture2D batiments = ChargerImage("building_strip");
            Texture2D arbres = ChargerImage("tree_strip");
            Texture2D sol = ChargerImage("ground1");

            // Vitesses de d�filement du HTML : b�timents 0.25, arbres 0.5, sol 1
            if (batiments != null)
                fondBatiments = new Background(batiments, SolY - batiments.Height, 0.25f, Largeur);
            if (arbres != null)
                fondArbres = new Background(arbres, SolY - arbres.Height * EchelleArbres, 0.5f, Largeur, EchelleArbres);
            ground = sol;

            Console.WriteLine("[INFO] ground1 = " + (sol == null ? "ABSENT" : sol.Width + "x" + sol.Height)
                + " | bug = " + (bug == null ? "ABSENT" : bug.Width + "x" + bug.Height));

            Window.Title = "L3 Survival";
        }

        // ---------- Niveau ----------
        private void CreerNiveau()
        {
            obstacles.Clear();
            obstaclesMondeX.Clear();
            obstaclesPhase.Clear();
            obstaclesTouches.Clear();
            offres.Clear();
            offresMondeX.Clear();
            offresBaseY.Clear();

            // 14 obstacles : dossier puis bug, en alternance
            for (int i = 0; i < NbObstacles; i++)
            {
                bool estBug = i % 2 == 1;
                int w = estBug ? (int)(34 * EchelleBug) : 42;
                int h = estBug ? (int)(28 * EchelleBug) : 44;

                obstacles.Add(new Obstacle(0, SolY - h, w, h, estBug ? "bug" : "dossier"));
                obstaclesMondeX.Add(760 + i * 230 + (float)hasard.NextDouble() * 50f);
                obstaclesPhase.Add((float)hasard.NextDouble() * 6f);
                obstaclesTouches.Add(false);
            }

            // Offres : nombre r�cup�r� depuis le XML
            for (int i = 0; i < NbOffres; i++)
            {
                offres.Add(new Offre(0, 0, 46, 32, Postes[i % Postes.Length]));
                offresMondeX.Add(450 + i * 330 + (float)hasard.NextDouble() * 40f);
                offresBaseY.Add(HauteursOffres[i % 3]);
            }
        }

        private int Niveau()
        {
            if (offresCollectees >= seuilVitesse3) return 3;
            if (offresCollectees >= seuilVitesse2) return 2;
            return 1;
        }

        // Place tous les objets � l'�cran selon la distance
        private void PlacerObjets(float d, int niveau)
        {
            for (int i = 0; i < obstacles.Count; i++)
            {
                Obstacle obs = obstacles[i];
                bool estBug = obs.TypeObstacle == "bug";
                float w = estBug ? (int)(34 * EchelleBug) : 42;
                float h = estBug ? (int)(28 * EchelleBug) : 44;

                float cx = obstaclesMondeX[i] - d + 100;
                if (estBug)
                    cx += MathF.Sin(tick * (0.03f + 0.02f * niveau) + obstaclesPhase[i]) * 45f;

                obs.Position = new Vector2(cx - w / 2f, SolY - h);
            }

            for (int i = 0; i < offres.Count; i++)
            {
                float ox = offresMondeX[i] - d + 100;
                float oy = offresBaseY[i];

                offres[i].Position = new Vector2(ox - 23, oy - 16);
            }
        }

        private bool EstAuSol()
        {
            return joueur.Bounds.Bottom >= SolY;
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState clavier = Keyboard.GetState();

            if (clavier.IsKeyDown(Keys.Escape))
                Exit();

            if ((victoire || defaite) && clavier.IsKeyDown(Keys.R))
            {
                Recommencer();
                return;
            }

            if (victoire || defaite)
            {
                base.Update(gameTime);
                return;
            }

            tick++;
            int niveau = Niveau();
            vitesse = VitessesNiveau[niveau];

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            joueur.Update(gameTime);

            if (invincibilite > 0) invincibilite--;

            // 1) la distance avance
            distance += vitesse * dt * 60f;
            PlacerObjets(distance, niveau);

            // 2) collision : un obstacle ne te touche qu'une seule fois
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (!obstaclesTouches[i] && joueur.Bounds.Intersects(obstacles[i].Bounds))
                {
                    obstaclesTouches[i] = true;
                    vies--;
                    offresCollectees = Math.Max(0, offresCollectees - 1);
                    invincibilite = 30;

                    if (vies <= 0)
                    {
                        vies = 0;
                        defaite = true;
                    }
                    break;
                }
            }

            // 3) positions finales pour l'affichage
            PlacerObjets(distance, Niveau());

            // 4) collecte des enveloppes
            for (int i = 0; i < offres.Count; i++)
            {
                if (!offres[i].EstCollectee && joueur.Bounds.Intersects(offres[i].Bounds))
                {
                    offres[i].EstCollectee = true;
                    offresCollectees++;
                }
            }

            // 5) le d�cor d�file
            fondBatiments?.Update(gameTime, vitesse);
            fondArbres?.Update(gameTime, vitesse);
            solDecalage = (solDecalage + vitesse * dt * 60f) % 150f;

            if (EstAuSol())
                tickMarche++;

            // 6) fin du niveau
            if (!defaite && distance >= DistanceFin)
            {
                if (offresCollectees >= OffresMin)
                    victoire = true;
                else
                    defaite = true;
            }

            Window.Title =
                "L3 Survival | Vies : " + vies +
                " | Offres : " + offresCollectees + "/" + NbOffres +
                " (min " + OffresMin + ") | V" + Niveau();

            if (victoire)
                Window.Title = "VICTOIRE ! Epreuve 1 validee (" + offresCollectees + " offres) - R pour rejouer";
            else if (defaite)
                Window.Title = (vies <= 0
                    ? "GAME OVER - plus de coeurs"
                    : "GAME OVER - il faut au moins " + OffresMin + " offres")
                    + " - R pour recommencer";

            basPrecedent = joueur.Bounds.Bottom;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(0x9a, 0xd4, 0xee));

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // Ciel
            if (sky != null)
                spriteBatch.Draw(sky, new Rectangle(0, 0, Largeur, SolY), Color.White);

            // Dcor
            fondBatiments?.Draw(spriteBatch);
            fondArbres?.Draw(spriteBatch);
            DessinerSol();

            // Drapeau d'arrive
            float xDrapeau = DistanceFin - distance + 100;
            if (flag != null && xDrapeau > -100 && xDrapeau < Largeur + 100)
            {
                spriteBatch.Draw(flag, new Rectangle((int)xDrapeau, SolY - 130, 65, 130), Color.White);
            }

            // Enveloppes
            if (envelope != null)
            {
                Rectangle sourceEnvelope = new Rectangle(209, 127, 1041, 619);

                foreach (Offre offre in offres)
                {
                    if (!offre.EstCollectee)
                        spriteBatch.Draw(envelope, offre.Bounds, sourceEnvelope, Color.White);
                }
            }

            // Obstacles
            for (int k = 0; k < obstacles.Count; k++)
            {
                Obstacle obs = obstacles[k];
                Color couleur = obstaclesTouches[k] ? Color.White * 0.45f : Color.White;

                if (obs.TypeObstacle == "bug" && bug != null)
                {
                    int saut = (tick / 8) % 2 == 0 ? 0 : -2;
                    Rectangle r = obs.Bounds;
                    r.Y += saut;
                    Rectangle? sourceBug = bug.Width > 200 ? new Rectangle(291, 129, 284, 214) : null;
                    spriteBatch.Draw(bug, r, sourceBug, couleur);
                }
                else if (obs.TypeObstacle == "dossier" && book != null)
                {
                    Rectangle sourceBook = new Rectangle(99, 328, 839, 431);
                    spriteBatch.Draw(book, obs.Bounds, sourceBook, couleur);
                }
            }

            DessinerChat();

            // C�urs
            for (int i = 0; i < viesInitialesXML(); i++)
            {
                Texture2D coeur = i < vies ? heartFull : heartEmpty;
                if (coeur != null)
                    spriteBatch.Draw(coeur, new Rectangle(14 + i * 34, 8, 28, 28), Color.White);
            }

            // Barre de progression en bas
            spriteBatch.Draw(pixel, new Rectangle(30, 486, 790, 8), Color.Black);
            spriteBatch.Draw(pixel,
                new Rectangle(30, 486, (int)(790 * MathHelper.Clamp(distance / DistanceFin, 0f, 1f)), 8),
                new Color(0xff, 0xd2, 0x3f));

            // �cran de fin
            if (victoire || defaite)
            {
                Color fond = victoire ? new Color(20, 80, 40) : new Color(90, 20, 20);
                spriteBatch.Draw(pixel, new Rectangle(150, 180, 550, 100), fond * 0.85f);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        private int viesInitialesXML()
        {
            return donneesJeu == null ? 3 : int.Parse(donneesJeu.LireValeur("viesInitiales"));
        }

        private void DessinerSol()
        {
            // terre de secours au cas o� l'image du sol manque
            spriteBatch.Draw(pixel, new Rectangle(0, SolY, Largeur, Hauteur - SolY), new Color(0xd9, 0xc9, 0xa3));

            if (ground == null)
                return;

            Rectangle? source = ground.Width == 64 ? new Rectangle(7, 8, 50, 44) : null;
            const int largeurTuile = 150;
            const int hauteurTuile = 132;

            for (int x = -(int)solDecalage; x < Largeur; x += largeurTuile)
                spriteBatch.Draw(ground, new Rectangle(x, SolY, largeurTuile, hauteurTuile), source, Color.White);
        }

        private void DessinerChat()
        {
            Rectangle b = joueur.Bounds;

            // juste un peu transparent apr�s un choc
            Color couleurChat = invincibilite > 0 ? Color.White * 0.6f : Color.White;

            if (catWalk == null)
            {
                spriteBatch.Draw(pixel, b, Color.Blue * (invincibilite > 0 ? 0.6f : 1f));
                return;
            }

            const int taille = 64;
            Rectangle dest = new Rectangle(b.Center.X - taille / 2, b.Bottom - taille, taille, taille);

            int nombreFrames = 4;
            int largeurFrame = catWalk.Width / nombreFrames;

            // Au sol : animation des 4 frames.
            // En saut : premi�re frame fixe.
            int frame = EstAuSol() ? (tickMarche / 8) % nombreFrames : 0;

            Rectangle source = new Rectangle(
                frame * largeurFrame,
                0,
                largeurFrame,
                catWalk.Height
            );

            spriteBatch.Draw(catWalk, dest, source, couleurChat);
        }

        private void Recommencer()
        {
            vies = viesInitialesXML();
            offresCollectees = 0;
            vitesse = VitessesNiveau[1];
            distance = 0f;
            tick = 0;
            tickMarche = 0;
            invincibilite = 0;
            solDecalage = 0f;
            basPrecedent = SolY;

            victoire = false;
            defaite = false;

            joueur = new Joueur(89, SolY - 34, 22, 34, SolY);
            CreerNiveau();
        }
    }
}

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
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Joueur joueur;
        private Texture2D pixel;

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

        private const int SolY = 400;
        private int vies = 3;
        private int scoreOffres = 0;
        private float multiplicateurVitesse = 1f;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 480;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            joueur = new Joueur(100, SolY - 40, 40, 40, SolY);

            obstacles.Add(new Obstacle(550, SolY - 45, 55, 45, "dossier"));
            obstacles.Add(new Obstacle(950, SolY - 45, 55, 45, "bug"));

            offres.Add(new Offre(350, SolY - 95, 45, 35, "Offre MIAGE"));
            offres.Add(new Offre(750, SolY - 120, 45, 35, "Alternance"));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            ChargerInfosXml();

            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            texSky = Content.Load<Texture2D>("sky1");
            texBuilding = Content.Load<Texture2D>("building");
            texGround = Content.Load<Texture2D>("ground");
            texObstacle = Content.Load<Texture2D>("Obstacle (2)");
            texEnvelope = Content.Load<Texture2D>("envelope");

            fondSky = new Background(texSky, 0f, vitesseBase: 0.5f, scale: 1f);

            float scaleBuilding = 0.4f;
            float posYBuilding = SolY - (texBuilding.Height * scaleBuilding);
            fondBuilding = new Background(texBuilding, posYBuilding, vitesseBase: 2f, scale: scaleBuilding);

            fondGround = new Background(texGround, SolY, vitesseBase: 5f, scale: 1f);
        }

        private void ChargerInfosXml()
        {
            string cheminXML = Path.Combine(AppContext.BaseDirectory, "XML", "jeu.xml");
            if (!File.Exists(cheminXML))
            {
                Window.Title = "L3 Survival | Course";
                return;
            }

            XmlDocument document = new XmlDocument();
            document.Load(cheminXML);

            XmlNamespaceManager ns = new XmlNamespaceManager(document.NameTable);
            ns.AddNamespace("j", "http://www.univ-grenoble-alpes.fr/l3miage/jeu");

            string titre = document.SelectSingleNode("/j:jeu/j:titre", ns)?.InnerText ?? "L3 Survival";
            string viesXml = document.SelectSingleNode("/j:jeu/j:viesInitiales", ns)?.InnerText;
            string monde = document.SelectSingleNode("/j:jeu/j:monde[1]/j:nomM", ns)?.InnerText ?? "Monde 1";
            string epreuve = document.SelectSingleNode("/j:jeu/j:monde[1]/j:epreuve[1]/j:nomE", ns)?.InnerText ?? "Course";

            if (int.TryParse(viesXml, out int v))
                vies = v;

            MettreAJourTitre(titre, monde, epreuve);
        }

        private void MettreAJourTitre(string titre = "L3 Survival", string monde = "Monde 1", string epreuve = "Course")
        {
            Window.Title = $"{titre} | {monde} | {epreuve} | Vies: {vies} | Offres: {scoreOffres}";
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            fondSky?.Update(gameTime, multiplicateurVitesse);
            fondBuilding?.Update(gameTime, multiplicateurVitesse);
            fondGround?.Update(gameTime, multiplicateurVitesse);

            joueur?.Update(gameTime);

            float vitesseDefilement = 4f * multiplicateurVitesse;

            foreach (var obs in obstacles)
            {
                obs.Update(gameTime, vitesseDefilement);

                if (joueur != null && joueur.Bounds.Intersects(obs.Bounds))
                {
                    vies = Math.Max(0, vies - 1);
                    obs.Position.X = graphics.PreferredBackBufferWidth + 200f;
                    MettreAJourTitre();
                }
                else if (obs.Position.X < -obs.Width)
                {
                    obs.Position.X = graphics.PreferredBackBufferWidth + 250f;
                }
            }

            foreach (var offre in offres)
            {
                offre.Update(gameTime, vitesseDefilement);

                if (!offre.EstCollectee && joueur != null && joueur.Bounds.Intersects(offre.Bounds))
                {
                    offre.EstCollectee = true;
                    scoreOffres++;
                    multiplicateurVitesse += 0.1f;
                    MettreAJourTitre();
                }
                else if (offre.Position.X < -offre.Width)
                {
                    offre.EstCollectee = false;
                    offre.Position.X = graphics.PreferredBackBufferWidth + 300f;
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            fondSky?.Draw(spriteBatch);
            fondBuilding?.Draw(spriteBatch);
            fondGround?.Draw(spriteBatch);

            foreach (var offre in offres)
            {
                if (!offre.EstCollectee && texEnvelope != null)
                {
                    spriteBatch.Draw(
                        texEnvelope,
                        offre.Bounds,
                        Color.White
                    );
                }
            }

            foreach (var obs in obstacles)
            {
                if (texObstacle != null)
                {
                    spriteBatch.Draw(
                        texObstacle,
                        obs.Bounds,
                        Color.White
                    );
                }
            }

            if (joueur != null && pixel != null)
            {
                spriteBatch.Draw(
                    pixel,
                    joueur.Bounds,
                    Color.Blue
                );
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
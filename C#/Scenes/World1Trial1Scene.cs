
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    public class World1Trial1Scene : Scene
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;

        private Texture2D _chat;
        private Texture2D _offreTexture;
        private Texture2D _obstacleTexture;

        private Joueur _joueur;

        private List<Offre> _offres = new();
        private List<Obstacle> _obstacles = new();

        private const int LargeurEcran = 1280;
        private const int SolY = 620;

        private int _vies = 3;
        private int _offresCollectees = 0;

        public World1Trial1Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

            // Chargement des textures
            _chat = Game.Content.Load<Texture2D>(
                "Assets/Characters/chat");

            _offreTexture = Game.Content.Load<Texture2D>(
                "Assets/Objects/Offre");

            _obstacleTexture = Game.Content.Load<Texture2D>(
                "Assets/Objects/Obstacle");

            // Texture utilisée pour dessiner le sol et les vies
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // Création du joueur
            _joueur = new Joueur(100, 500, 70, 90, SolY);

            // Création des 9 offres
            _offres.Add(new Offre(300, 540, 65, 42, "Offre 1"));
            _offres.Add(new Offre(500, 470, 65, 42, "Offre 2"));
            _offres.Add(new Offre(700, 540, 65, 42, "Offre 3"));
            _offres.Add(new Offre(900, 470, 65, 42, "Offre 4"));
            _offres.Add(new Offre(1100, 540, 65, 42, "Offre 5"));
            _offres.Add(new Offre(150, 400, 65, 42, "Offre 6"));
            _offres.Add(new Offre(400, 350, 65, 42, "Offre 7"));
            _offres.Add(new Offre(800, 350, 65, 42, "Offre 8"));
            _offres.Add(new Offre(1050, 300, 65, 42, "Offre 9"));

            // Création des obstacles
            _obstacles.Add(new Obstacle(
                new Vector2(350, 550), 80, 50));

            _obstacles.Add(new Obstacle(
                new Vector2(650, 550), 80, 50));

            _obstacles.Add(new Obstacle(
                new Vector2(950, 550), 80, 50));
        }

        public override void Update(GameTime gameTime)
        {
            // Mise à jour du joueur
            _joueur.Update(gameTime, LargeurEcran);

            // Détection des offres collectées
            for (int i = _offres.Count - 1; i >= 0; i--)
            {
                if (_joueur.Touche(_offres[i]))
                {
                    _offres[i].EstCollectee = true;
                    _offres.RemoveAt(i);
                    _offresCollectees++;
                }
            }

            // Détection des collisions avec les obstacles
            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                if (_joueur.Touche(_obstacles[i]))
                {
                    _vies--;

                    // On retire l'obstacle touché pour éviter
                    // de perdre plusieurs vies sur la même collision.
                    _obstacles.RemoveAt(i);
                }
            }
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(
                samplerState: SamplerState.PointClamp);

            // Dessin du sol
            _spriteBatch.Draw(
                _pixel,
                new Rectangle(0, SolY, LargeurEcran, 100),
                Color.ForestGreen);

            // Dessin des offres
            foreach (Offre offre in _offres)
            {
                _spriteBatch.Draw(
                    _offreTexture,
                    offre.Bounds,
                    Color.White);
            }

            // Dessin des obstacles
            foreach (Obstacle obstacle in _obstacles)
            {
                _spriteBatch.Draw(
                    _obstacleTexture,
                    obstacle.Bounds,
                    Color.White);
            }

            // Dessin du joueur
            _spriteBatch.Draw(
                _chat,
                _joueur.Bounds,
                Color.White);

            // Affichage des vies sous forme de carrés rouges
            for (int i = 0; i < _vies; i++)
            {
                _spriteBatch.Draw(
                    _pixel,
                    new Rectangle(30 + i * 35, 30, 25, 25),
                    Color.Red);
            }

            _spriteBatch.End();
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
            _chat?.Dispose();
            _offreTexture?.Dispose();
            _obstacleTexture?.Dispose();
        }
    }
}

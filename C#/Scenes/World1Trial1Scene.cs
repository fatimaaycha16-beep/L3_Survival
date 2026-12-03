using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    public class World1Trial1Scene : Scene
    {
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private Joueur _joueur;
        private Texture2D _chat;
        private Texture2D _chatAnimations;

        public World1Trial1Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
            _chat = Game.Content.Load<Texture2D>("Assets/Characters/chat");

            // Création d'une texture blanche de 1 pixel
            _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            // Création du joueur
            _joueur = new Joueur();
            
            _chatAnimations = Game.Content.Load<Texture2D>(
                "Assets/Characters/ChatAnimations"
            );
        }

        public override void Update(GameTime gameTime)
        {
            // Mise à jour des déplacements du joueur
            _joueur.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            // Dessiner le sol
            _spriteBatch.Draw(
                _pixel,
                new Rectangle(0, 620, 1280, 100),
                Color.ForestGreen
            );

            // Dessiner le joueur
            
            Rectangle rectangleSource = new Rectangle(704, 150, 208, 150);
            _spriteBatch.Draw(
                   
                        _chatAnimations,
                        _joueur.Bounds,
                        rectangleSource,
                        Color.White
                    
            );
            
            _spriteBatch.Draw(
                _chat,
                _joueur.Bounds,
                Color.White
            );

            _spriteBatch.End();
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
            _pixel?.Dispose();
            _chat?.Dispose();
            _chatAnimations?.Dispose();
        }
    }
}
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using L3_Survival.Core;

namespace L3_Survival.Scenes
{
    public class World1Trial1Scene : Scene
    {
        private SpriteBatch _spriteBatch;

        public World1Trial1Scene(Game1 game) : base(game)
        {
        }

        public override void Initialize()
        {
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        }

        public override void Update(GameTime gameTime)
        {
            // La logique du jeu sera ajoutée progressivement.
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin();

            // Affichage temporaire pour vérifier la transition.
            // Nous ajouterons ensuite le véritable décor.
            
            _spriteBatch.End();
        }

        public override void Dispose()
        {
            _spriteBatch?.Dispose();
        }
    }
}
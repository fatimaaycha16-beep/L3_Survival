using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival.scene;
    /// <summary>
    /// Classe abstraite representant une scène du jeu
    /// Toutes les scenes heriteront de cette classe
    /// </summary>
    public abstract class Scene
    {
        protected Game1 Game;
        protected Scene(Game1 game)
        {
            Game = game;
        }
        public virtual void LoadContent()
        {
        }
        public virtual void UnloadContent()
        {
        }
        public virtual void Update(GameTime gameTime)
        {
        }
        public virtual void Draw(SpriteBatch spriteBatch)
        {
        }
        /// <summary>
        ///ecrit un texte centre horizontalement sur lecran.
        /// </summary>
        protected void EcrireCentre(SpriteBatch spriteBatch, string texte, int y, float echelle, Color couleur)
        {
            Vector2 taille = Game._Font.MeasureString(texte) * echelle;
            Vector2 position = new Vector2((Game1.Largeur - taille.X) / 2, y);
            spriteBatch.DrawString(Game._Font, texte, position, couleur, 0f, Vector2.Zero, echelle,
                SpriteEffects.None, 0f);
        }
        
    }
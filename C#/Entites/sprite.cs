using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival
{
    /// <summary>
    /// Classe abstraite tout en haut de la hierarchie des objets du jeu.
    /// Un Sprite est un rectangle a l'ecran (position + taille)
    /// qui peut avoir une texture et sait se dessiner.
    ///
    /// Hierarchie : Sprite -> Entity -> Joueur, Obstacle, Offre, ObjetTombant
    /// </summary>
    public abstract class Sprite
    {
        // Position du coin haut-gauche a l'ecran.
        public Vector2 Position;

        // Taille du rectangle en pixels.
        public int Width;
        public int Height;

        // Texture a dessiner (peut rester null : la scene dessine alors elle-meme l'objet).
        public Texture2D Texture { get; set; }

        // Couleur appliquee a la texture (blanc = couleurs d'origine).
        public Color Couleur { get; set; } = Color.White;

        /// <summary>
        /// Rectangle occupe a l'ecran, utilise pour le dessin et les collisions.
        /// </summary>
        public Rectangle Bounds =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                Width,
                Height
            );

        protected Sprite(float x, float y, int width, int height)
        {
            Position = new Vector2(x, y);
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Dessine la texture dans le rectangle Bounds.
        /// Les classes filles peuvent redefinir cette methode (override).
        /// </summary>
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (Texture != null)
                spriteBatch.Draw(Texture, Bounds, Couleur);
        }
    }
}

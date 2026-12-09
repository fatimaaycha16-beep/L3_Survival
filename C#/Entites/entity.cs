using Microsoft.Xna.Framework;

namespace L3_Survival
{
    /// <summary>
    /// Un objet du jeu qui bouge : il herite de Sprite (position, taille, dessin)
    /// et ajoute une vitesse, un deplacement et la detection de collision.
    /// </summary>
    public class Entity : Sprite
    {
        // Vitesse en pixels par seconde.
        public Vector2 Vitesse;

        public Entity(float x, float y, int width, int height)
            : base(x, y, width, height)
        {
            Vitesse = Vector2.Zero;
        }

        /// <summary>
        /// Retourne true si cette entite touche l'autre (les rectangles se chevauchent).
        /// </summary>
        public bool Touche(Entity autre)
        {
            return Bounds.Intersects(autre.Bounds);
        }

        /// <summary>
        /// Deplace l'entite selon sa vitesse.
        /// Les classes filles peuvent redefinir cette methode (override).
        /// </summary>
        public virtual void Update(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Vitesse * deltaTime;
        }
    }
}

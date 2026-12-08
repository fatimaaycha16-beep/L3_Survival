using Microsoft.Xna.Framework;

namespace L3_Survival
{
    public class Entity
    {
        public Vector2 Position;
        public Vector2 Vitesse;

        public int Width;
        public int Height;

        public Rectangle Bounds =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                Width,
                Height
            );

        public Entity(float x, float y, int width, int height)
        {
            Position = new Vector2(x, y);
            Vitesse = Vector2.Zero;

            Width = width;
            Height = height;
        }

        public bool Touche(Entity autre)
        {
            return Bounds.Intersects(autre.Bounds);
        }

        public virtual void Update(GameTime gameTime)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Vitesse * deltaTime;
        }
    }
}
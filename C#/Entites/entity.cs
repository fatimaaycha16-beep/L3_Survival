using Microsoft.Xna.Framework;

namespace L3_Survival {
    public class Entity {
        public Vector2 Position;
        public Vector2 Vitesse;      //(0,0) = ne bouge pas
        public int Width;
        public int Height;
        public const int MaxCollisions = 3;
        public int NbCollisions;

        
        public bool EstArrete => NbCollisions >= MaxCollisions;

        private bool touch;     //compte combien de fois en vas toucher un element 
        public Entity(float x, float y, int width, int height) {
            Position = new Vector2(x, y);
            Vitesse = Vector2.Zero;
            Width = width;
            Height = height;
        }

        public Rectangle Bounds =>
            new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

        public bool Touche(Entity autre) => Bounds.Intersects(autre.Bounds);

        public virtual void Update() {
            if (EstArrete) return;   // apres 3 collisions, elle ne bouge plus
            Position += Vitesse;
        }

        public void GererCollision(Entity autre) {
            bool touche = Touche(autre);

            // On compte seulement au moment ou le contact COMMENCE
            if (touche && !touch)
                NbCollisions++;

            touch = touche;
        }
    }
}
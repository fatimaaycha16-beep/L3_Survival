using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    public class Joueur
    {
        public Vector2 Position;
        public int Largeur;
        public int Hauteur;

        private float vitesseY = 0f;
        private const float Gravite = 900f;
        private const float ForceSaut = -520f; // saut plus haut (avant : -420)

        private float solY;
        private bool estAuSol = true;

        private KeyboardState ancienClavier;

        public Rectangle Bounds =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                Largeur,
                Hauteur
            );
        
        public bool Touche(Entity autre)
        {
            return Bounds.Intersects(autre.Bounds);
        }

        public Joueur(
            float x,
            float y,
            int largeur,
            int hauteur,
            float solY)
        {
            Position = new Vector2(x, y);

            Largeur = largeur;
            Hauteur = hauteur;

            this.solY = solY;
        }
        
        

        public void Update(GameTime gameTime)
        {
            float dt =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            KeyboardState clavier = Keyboard.GetState();

            // Saut uniquement lorsque le joueur est au sol.
            bool demandeSaut =
                clavier.IsKeyDown(Keys.Space) ||
                clavier.IsKeyDown(Keys.Up);

            bool nouvellePression =
                demandeSaut &&
                ancienClavier.IsKeyUp(Keys.Space) &&
                ancienClavier.IsKeyUp(Keys.Up);

            if (nouvellePression && estAuSol)
            {
                vitesseY = ForceSaut;
                estAuSol = false;
            }

            // Gravité.
            vitesseY += Gravite * dt;
            Position.Y += vitesseY * dt;

            // Collision avec le sol.
            if (Position.Y >= solY - Hauteur)
            {
                Position.Y = solY - Hauteur;
                vitesseY = 0f;
                estAuSol = true;
            }

            // X ne change jamais : le joueur reste à gauche.
            ancienClavier = clavier;
        }
    }
}
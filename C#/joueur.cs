using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    public class Joueur
    {
        public Vector2 Position;
        public int Largeur;
        public int Hauteur;

        private float _vitesseX = 240f;
        private float _vitesseY = 0f;
        private float _gravite = 900f;
        private float _forceSaut = -420f;
        private float _solY;
        private bool _estAuSol;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Largeur, Hauteur);

        public Joueur(float x, float y, int largeur, int hauteur, float solY)
        {
            Position = new Vector2(x, y);
            Largeur = largeur;
            Hauteur = hauteur;
            _solY = solY;
            _estAuSol = true;
        }

        public void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var clavier = Keyboard.GetState();

            // Déplacement horizontal
            if (clavier.IsKeyDown(Keys.Left) || clavier.IsKeyDown(Keys.Q))
                Position.X -= _vitesseX * dt;
            if (clavier.IsKeyDown(Keys.Right) || clavier.IsKeyDown(Keys.D))
                Position.X += _vitesseX * dt;

            // Saut (Espace ou Flèche Haut)
            if ((clavier.IsKeyDown(Keys.Space) || clavier.IsKeyDown(Keys.Up)) && _estAuSol)
            {
                _vitesseY = _forceSaut;
                _estAuSol = false;
            }

            // Gravité
            _vitesseY += _gravite * dt;
            Position.Y += _vitesseY * dt;

            // Collision avec le sol
            if (Position.Y >= _solY - Hauteur)
            {
                Position.Y = _solY - Hauteur;
                _vitesseY = 0f;
                _estAuSol = true;
            }
        }
    }
}
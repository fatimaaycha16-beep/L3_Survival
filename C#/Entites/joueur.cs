
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    public class Joueur : Entity
    {
        private const float VitesseDeplacement = 250f;
        private const float Gravite = 900f;
        private const float ForceSaut = -420f;

        private readonly float _solY;
        private bool _estAuSol = true;

        private KeyboardState _ancienClavier;

        public Joueur(float x, float y, int largeur, int hauteur, float solY)
            : base(x, y, largeur, hauteur)
        {
            _solY = solY;
        }

        public void Update(GameTime gameTime, int largeurEcran)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            KeyboardState clavier = Keyboard.GetState();

            // Déplacement horizontal
            Vitesse.X = 0f;

            if (clavier.IsKeyDown(Keys.Right))
                Vitesse.X = VitesseDeplacement;

            if (clavier.IsKeyDown(Keys.Left))
                Vitesse.X = -VitesseDeplacement;

            // Détection d'une nouvelle pression pour sauter
            bool demandeSaut =
                clavier.IsKeyDown(Keys.Space) ||
                clavier.IsKeyDown(Keys.Up);

            bool nouvellePression =
                demandeSaut &&
                _ancienClavier.IsKeyUp(Keys.Space) &&
                _ancienClavier.IsKeyUp(Keys.Up);

            if (nouvellePression && _estAuSol)
            {
                Vitesse.Y = ForceSaut;
                _estAuSol = false;
            }

            // Gravité
            Vitesse.Y += Gravite * dt;

            // Mise à jour de la position
            Position += Vitesse * dt;

            // Limites horizontales de l'écran
            if (Position.X < 0)
                Position.X = 0;

            if (Position.X + Width > largeurEcran)
                Position.X = largeurEcran - Width;

            // Collision avec le sol
            if (Position.Y + Height >= _solY)
            {
                Position.Y = _solY - Height;
                Vitesse.Y = 0f;
                _estAuSol = true;
            }

            _ancienClavier = clavier;
        }
    }
}

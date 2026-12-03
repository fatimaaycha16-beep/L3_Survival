using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    public class Joueur : Entity
    {
        // Paramètres du déplacement
        private const float VitesseDeplacement = 250f;
        private const float Gravite = 1000f;
        private const float ForceSaut = -450f;

        // Position du sol
        private const float Sol = 620f;

        private bool _estAuSol = true;

        // Constructeur
        public Joueur()
            : base(100, Sol - 120, 100, 120)
        {
        }

        public void Update(GameTime gameTime)
        {
            // Temps écoulé depuis la dernière mise à jour
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            KeyboardState clavier = Keyboard.GetState();

            // Déplacement horizontal
            Vitesse.X = 0;

            if (clavier.IsKeyDown(Keys.Right))
                Vitesse.X = VitesseDeplacement;

            if (clavier.IsKeyDown(Keys.Left))
                Vitesse.X = -VitesseDeplacement;

            // Saut
            if (clavier.IsKeyDown(Keys.Space) && _estAuSol)
            {
                Vitesse.Y = ForceSaut;
                _estAuSol = false;
            }

            // Gravité
            Vitesse.Y += Gravite * deltaTime;

            // Mise à jour de la position
            Position += Vitesse * deltaTime;

            // Empêcher le joueur de sortir de l'écran
            if (Position.X < 0)
                Position.X = 0;

            if (Position.X > 1280 - Width)
                Position.X = 1280 - Width;

            // Collision avec le sol
            if (Position.Y + Height >= Sol)
            {
                Position.Y = Sol - Height;
                Vitesse.Y = 0;
                _estAuSol = true;
            }
        }
    }
}
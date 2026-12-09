using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival
{
    /// <summary>
    /// Le chat que dirige le joueur pendant la course.
    /// Il HERITE de Entity : on recupere Position, Width, Height, Bounds,
    /// Vitesse et Touche(). Il redefinit Update() pour ajouter le saut et la gravite.
    /// </summary>
    public class Joueur : Entity
    {
        private const float Gravite = 900f;
        private const float ForceSaut = -520f; // saut plus haut (avant : -420)

        private float solY;
        private bool estAuSol = true;

        private KeyboardState ancienClavier;

        public Joueur(
            float x,
            float y,
            int largeur,
            int hauteur,
            float solY)
            : base(x, y, largeur, hauteur)
        {
            this.solY = solY;
        }

        /// <summary>
        /// Saut, gravite et collision avec le sol.
        /// La vitesse verticale est rangee dans Vitesse.Y (herite de Entity).
        /// </summary>
        public override void Update(GameTime gameTime)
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
                Vitesse.Y = ForceSaut;
                estAuSol = false;
            }

            // Gravite.
            Vitesse.Y += Gravite * dt;

            // X ne change jamais : le joueur reste a gauche (Vitesse.X = 0).
            // base.Update() applique la vitesse a la position.
            base.Update(gameTime);

            // Collision avec le sol.
            if (Position.Y >= solY - Height)
            {
                Position.Y = solY - Height;
                Vitesse.Y = 0f;
                estAuSol = true;
            }

            ancienClavier = clavier;
        }
    }
}

using Microsoft.Xna.Framework;
using System;
namespace L3_Survival
{
    public class Obstacle : Entity
    {
        public string TypeObstacle { get; set; } // "dossier" ou "bug" selon jeu.xsd

        public Obstacle(float x, float y, int width, int height, string typeObstacle = "dossier")
            : base(x, y, width, height)
        {
            TypeObstacle = typeObstacle;
        }

        private float _temps;
        private float _ondulationPrecedente;

        public void Update(GameTime gameTime, float vitesseX)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _temps += dt;

            // le bug oscille gauche/droite, le dossier reste fixe
            float ondulation = TypeObstacle == "bug" ? (float)Math.Sin(_temps * 2.5f) * 30f : 0f;

            Position = new Vector2(
                Position.X - vitesseX * dt * 60f + (ondulation - _ondulationPrecedente),
                Position.Y);
            _ondulationPrecedente = ondulation;
        }
    }
}
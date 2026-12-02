using Microsoft.Xna.Framework;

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

        public void Update(GameTime gameTime, float vitesseX)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position = new Vector2(Position.X - vitesseX * dt * 60f, Position.Y);
        }
    }
}
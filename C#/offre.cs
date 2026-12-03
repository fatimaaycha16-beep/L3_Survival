using Microsoft.Xna.Framework;

namespace L3_Survival
{
    public class Offre : Entity
    {
        public string TitreOffre { get; set; }
        public bool EstCollectee { get; set; }

        public Offre(float x, float y, int width, int height, string titreOffre = "Offre de stage")
            : base(x, y, width, height)
        {
            TitreOffre = titreOffre;
            EstCollectee = false;
        }

        public void Update(GameTime gameTime, float vitesseX)
        {
            // IMPORTANT : on continue de la faire défiler même si elle est collectée,
            // sinon elle reste bloquée à l'écran et ne réapparaît jamais.
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position = new Vector2(Position.X - vitesseX * dt * 60f, Position.Y);
        }
    }
}
using Microsoft.Xna.Framework;

namespace L3_Survival
{
    public class Offre : Entity
    {
        public string TitreOffre { get; set; }

        public bool EstCollectee { get; set; }

        public Offre(
            float x,
            float y,
            int largeur,
            int hauteur,
            string titreOffre)
            : base(x, y, largeur, hauteur)
        {
            TitreOffre = titreOffre;
            EstCollectee = false;
        }

        public void Update(GameTime gameTime, float vitesseMonde)
        {
            if (EstCollectee)
                return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // L'offre se déplace avec le monde vers la gauche.
            Position.X -= vitesseMonde * dt;
        }
    }
}
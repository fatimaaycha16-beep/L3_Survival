using Microsoft.Xna.Framework;

namespace L3_Survival
{
    public class Obstacle : Entity
    {
        public Obstacle(Vector2 position, int largeur, int hauteur)
            : base(position.X, position.Y, largeur, hauteur)
        {
        }
    }
}
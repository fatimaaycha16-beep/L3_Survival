using Microsoft.Xna.Framework;

namespace L3_Survival;

public class Obstacle : entity
{
    public Obstacle(Vector2 position, int largeur, int hauteur)
    {
        Position = position;
        Largeur = largeur;
        Hauteur = hauteur;
    }

    public bool Touche(Entite autre)
    {
        return Zone.Intersects(autre.Zone);
    }
}
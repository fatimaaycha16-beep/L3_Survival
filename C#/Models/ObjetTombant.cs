using Microsoft.Xna.Framework;

namespace L3_Survival.Models
{
    /// <summary>
    /// Une competence (ou un piege) qui tombe du haut de l'ecran pendant l'entretien.
    /// Elle HERITE de Entity : on recupere la position, la vitesse, la boite de
    /// collision (Bounds), la methode Touche() et le deplacement Update().
    /// </summary>
    public class ObjetTombant : Entity
    {
        // l'ingredient represente (Java, Git, Procrastination...)
        public Ingredient _Ingredient { get; init; }

        public bool EstPiege => _Ingredient._EstPiege;

        public ObjetTombant(Ingredient ingredient, float x, float y, int taille, float vitesseChute)
            : base(null, new Vector2(x, y), taille, taille) // texture null : la scene dessine l'image de l'ingredient
        {
            _Ingredient = ingredient;

            // l'objet descend tout droit : vitesse seulement sur l'axe Y
            Vitesse = new Vector2(0, vitesseChute);
        }

        /// <summary>
        /// Retourne true quand l'objet a depasse la ligne du sol (il est rate).
        /// </summary>
        public bool AToucheLeSol(int solY)
        {
            return Position.Y > solY;
        }
    }
}

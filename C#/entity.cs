using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
/// Classe de base pour les objets mobiles qui heritent de Sprite.
/// </summary>
public class Entity : Sprite
{
    /// <summary>
    /// Vitesse de deplacement en pixels par seconde.
    /// </summary>
    public Vector2 Vitesse;

    /// <summary>
    /// Initialise une entite a partir de sa texture, sa position et ses dimensions.
    /// </summary>
    public Entity(Texture2D texture, Vector2 position, int width, int height)
        : base(texture, position, width, height)
    {
        Vitesse = Vector2.Zero;
    }

    /// <summary>
    /// Met a jour la position de l'entite si elle est active.
    /// </summary>
    public override void Update(GameTime gameTime)
    {
        if (!IsActive)
            return;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position += Vitesse * dt;
    }
}
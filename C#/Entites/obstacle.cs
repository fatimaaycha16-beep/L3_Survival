using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
/// Obstacle à éviter : "dossier" (immobile) ou "bug" (oscille de gauche à droite).
/// </summary>
public class Obstacle : Entity
{
    /// <summary>Type de l'obstacle, tel que défini dans jeu.xsd (DOSSIER ou BUG).</summary>
    public JeuData.Obstacle.TypeObstacle TypeObstacle { get; set; }

    /// <summary>Position de l'obstacle dans le monde (avant défilement).</summary>
    public float MondeX { get; set; }

    /// <summary>Décalage de l'oscillation du bug.</summary>
    public float Phase { get; set; }

    /// <summary>Vrai si l'obstacle a déjà fait perdre une vie.</summary>
    public bool DejaTouche { get; set; }

    public Obstacle(Texture2D texture, Rectangle? source, float x, float y, int width, int height,
        JeuData.Obstacle.TypeObstacle typeObstacle)
        : base(texture, new Vector2(x, y), width, height)
    {
        _Source = source;
        TypeObstacle = typeObstacle;
    }

    /// <summary>
    /// Place l'obstacle à l'écran selon la distance parcourue.
    /// Le bug oscille de gauche à droite, le dossier reste fixe.
    /// </summary>
    public void Update(GameTime gameTime, float distance, float temps, int niveau)
    {
        float x = MondeX - distance + 100 - Width / 2f;
        if (TypeObstacle == JeuData.Obstacle.TypeObstacle.BUG)
            x += (float)Math.Sin(temps * (1.8f + 1.2f * niveau) + Phase) * 45f;

        Position = new Vector2(x, Position.Y);
    }

    /// <summary>Dessine l'obstacle, plus transparent s'il a déjà été touché.</summary>
    public override void Draw(SpriteBatch spriteBatch)
    {
        _Color = DejaTouche ? Color.White * 0.45f : Color.White;
        base.Draw(spriteBatch);
    }
}
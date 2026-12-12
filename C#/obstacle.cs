using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
///represente l obstacle a éviter: "dossier" immobile ou "bug" oscille gauche et droite
/// </summary>
public class Obstacle : Entity
{
    //type de l'obstacle(dossier ou bug)
    public JeuData.Obstacle.TypeObstacle TypeObstacle { get; set; }

    //position de l'obstacle dans le monde (avant défilement)
    public float MondeX { get; set; }

    //décalage de l'oscillation du bug
    public float Phase { get; set; }

    //vrai si l'obstacle a dejq fait perdre une vie
    public bool DejaTouche { get; set; }

    public Obstacle(Texture2D texture, Rectangle? source, float x, float y, int width, int height,
        JeuData.Obstacle.TypeObstacle typeObstacle)
        : base(texture, new Vector2(x, y), width, height)
    {
        _Source = source;
        TypeObstacle = typeObstacle;
    }

    /// <summary>
    ///place l'obstacle à l'écran selon la distance parcourue
    ///le bug oscille de gauche a droite et le dossier reste fixe
    /// </summary>
    public void Update(GameTime gameTime, float distance, float temps, int niveau)
    {
        float x = MondeX - distance + 100 - Width / 2f;
        if (TypeObstacle == JeuData.Obstacle.TypeObstacle.BUG)
            x += (float)Math.Sin(temps * (1.8f + 1.2f * niveau) + Phase) * 45f;

        Position = new Vector2(x, Position.Y);
    }

    //dessine l'obstacle, plus transparent s'il a deja été touché
    public override void Draw(SpriteBatch spriteBatch)
    {
        _Color = DejaTouche ? Color.White * 0.45f : Color.White;
        base.Draw(spriteBatch);
    }
}
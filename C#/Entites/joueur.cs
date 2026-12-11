using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace L3_Survival;

// Joueur (chat) : gère le saut, la gravité et l'affichage du chat.
public class Joueur : Entity
{
    // valeurs reglees pour la course de World1Trial1Scene (ecran 1280x720, saut plus haut)
    private const float Gravite = 900f;
    private const float ImpulsionSaut = -520f;
    private const int TailleAffichage = 64;

    private readonly float _solY;

    public Joueur(Texture2D texture, float x, float y, int width, int height, float solY)
        : base(texture, new Vector2(x, y), width, height)
    {
        _solY = solY;
    }

    public override void Update(GameTime gameTime)
    {
        if (!IsActive)
            return;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState clavier = Keyboard.GetState();

        bool estAuSol = Position.Y + Height >= _solY;
        bool veutSauter = clavier.IsKeyDown(Keys.Space) || clavier.IsKeyDown(Keys.Up);

        if (estAuSol && veutSauter)
        {
            Vitesse.Y = ImpulsionSaut;
        }

        Vitesse.Y += Gravite * dt;
        base.Update(gameTime);

        if (Position.Y + Height >= _solY)
        {
            Position.Y = _solY - Height;
            Vitesse.Y = 0f;
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (!IsActive || _texture == null || spriteBatch == null)
            return;

        Rectangle source = _Source ?? _texture.Bounds;
        Rectangle dest = new Rectangle(
            Bounds.Center.X - TailleAffichage / 2,
            Bounds.Bottom - TailleAffichage,
            TailleAffichage,
            TailleAffichage);

        spriteBatch.Draw(_texture, dest, source, _Color);
    }
}
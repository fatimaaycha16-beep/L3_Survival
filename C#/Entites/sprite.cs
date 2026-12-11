using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
/// Classe abstraite de base pour tout objet graphique affiché à l'écran.
/// </summary>
public abstract class Sprite
{
    protected Texture2D _texture;

    /// <summary>
    /// Position du coin supérieur gauche du sprite.
    /// </summary>
    public Vector2 Position;

    /// <summary>
    /// Largeur en pixels.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Hauteur en pixels.
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Teinte de rendu (Color.White = image normale).
    /// </summary>
    public Color _Color { get; set; } = Color.White;

    /// <summary>
    /// Rectangle source optionnel pour les planches de sprites (null = image complète).
    /// </summary>
    public Rectangle? _Source { get; set; }

    /// <summary>
    /// Indique si le sprite est actif (mis à jour et dessiné).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Rectangle de collision / dessin du sprite.
    /// </summary>
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    /// <summary>
    /// Initialise un sprite avec sa texture, sa position et ses dimensions.
    /// </summary>
    protected Sprite(Texture2D texture, Vector2 position, int width, int height)
    {
        _texture = texture;
        Position = position;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Met à jour la logique du sprite.
    /// </summary>
    public virtual void Update(GameTime gameTime) { }

    /// <summary>
    /// Dessine le sprite s'il est actif et possède une texture.
    /// </summary>
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        if (!IsActive || _texture == null || spriteBatch == null)
            return;

        spriteBatch.Draw(_texture, Bounds, _Source, _Color);
    }
}
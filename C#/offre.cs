using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
/// Offre (enveloppe) à collecter. Une offre collectée devient inactive (invisible, sans collision).
/// </summary>
public class Offre : Entity
{
    /// <summary>Libellé de l'offre (poste lu dans jeu.xml).</summary>
    public string TitreOffre { get; set; }

    /// <summary>Position de l'offre dans le monde (avant défilement).</summary>
    public float MondeX { get; set; }

    /// <summary>Hauteur (centre) de l'offre à l'écran.</summary>
    public int BaseY { get; set; }

    /// <summary>Vrai si l'offre a été ramassée.</summary>
    public bool EstCollectee
    {
        get => !IsActive;
        set => IsActive = !value;
    }

    public Offre(Texture2D texture, Rectangle? source, float x, float y, int width, int height, string titreOffre = "Offre de stage")
        : base(texture, new Vector2(x, y), width, height)
    {
        _Source = source;
        TitreOffre = titreOffre;
    }

    /// <summary>Place l'offre à l'écran selon la distance parcourue.</summary>
    public void Update(GameTime gameTime, float distance)
    {
        Position = new Vector2(MondeX - distance + 100 - Width / 2f, BaseY - Height / 2f);
    }
}
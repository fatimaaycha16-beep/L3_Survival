using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
/// Offre (enveloppe) a collecter/ Une offre collecte devient inactive /invisible
/// </summary>
public class Offre : Entity
{
    //ajout identifiant de loffre dans jeu.xml  pour enregistrer dans joueur.xml
    public string IdO { get; set; }

    /// <summary>Libelle de loffre (poste lu dans jeu.xml)</summary>
    public string TitreOffre { get; set; }

    ///<summary>Position de loffre dans le monde (avant difilement)</summary>
    public float MondeX { get; set; }

    ///<summary>Hauteur (centre) de loffre a lecran
    /// </summary>
    public int BaseY { get; set; }

    ///<summary>Vrai si loffre a ete ramasse
    /// </summary>
    public bool EstCollectee
    {
        get => !IsActive;
        set => IsActive = !value;
    }

    //ajout du parametre optionnel string idO = "" pour correspondre a lappel dans Game1.CreerNiveau()
    public Offre(Texture2D texture, Rectangle? source, float x, float y, int width, int height,
        string titreOffre = "Offre de stage", string idO = "")
        : base(texture, new Vector2(x, y), width, height)
    {
        _Source = source;
        TitreOffre = titreOffre;
        IdO = idO;
    }

    ///<summary>Place loffre a lecran selon la distance parcourue
    /// </summary>
    public void Update(GameTime gameTime, float distance)
    {
        Position = new Vector2(MondeX - distance + 100 - Width / 2f, BaseY - Height / 2f);
    }
}
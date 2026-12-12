using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace L3_Survival;

/// <summary>
///offre(enveloppe) a collecter/ Une offre collecte devient inactive/invisible
/// </summary>
public class Offre : Entity
{
    //ajout identifiant de loffre dans jeu.xml pour enregistrer dans joueur.xml
    public string IdO { get; set; }

    //libelle de loffre(poste lu dans jeu.xml)
    public string TitreOffre { get; set; }

    //position de loffre dans le monde(avant difilement)
    public float MondeX { get; set; }

    //hauteur(centre) de loffre a lecran
    public int BaseY { get; set; }

    //vrai si loffre a ete ramasse
    // +pratique pour l utiliser dans game1 directement 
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

    //place loffre a lecran selon la distance parcourue
    public void Update(GameTime gameTime, float distance)
    {
        //position horizontale calculee selon le defilement et hauteur 
        Position = new Vector2(MondeX - distance + 100 - Width / 2f, BaseY - Height / 2f);
    }
}
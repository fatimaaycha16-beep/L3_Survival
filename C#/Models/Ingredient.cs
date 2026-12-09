using System;

namespace L3_Survival.Models
{
    /// <summary>
    /// Un ingredient du comptoir de l'atelier CV.
    /// Chaque ingredient represente une competence (Java, Git...) ou un piege
    /// (Procrastination, Malbouffe...). Il est cree a partir d'une competence lue dans jeu.xml.
    /// Classe ecrite avec un constructeur primaire et des proprietes init (voir cours C#).
    /// </summary>
    public sealed class Ingredient(String id, String nom, String image, bool estPiege, bool afficherLogo)
    {
        // identifiant de la competence dans jeu.xml (ex : "01")
        public String _Id { get; init; } = id;

        // nom affiche (ex : "Java")
        public String _Nom { get; init; } = nom;

        // nom du fichier image dans Content/Assets/Ingredients (sans .png)
        public String _Image { get; init; } = image;

        // true si l'ingredient est un piege
        public bool _EstPiege { get; init; } = estPiege;

        // true : on affiche le logo seulement, false : on affiche le nom seulement
        public bool _AfficherLogo { get; init; } = afficherLogo;

        /// <summary>
        /// Cree un ingredient a partir d'une competence lue dans le XML.
        /// </summary>
        public static Ingredient DepuisCompetence(JeuData.Competence competence)
        {
            bool afficherLogo = competence._Affichage == JeuData.Competence.TypeAffichage.LOGO;
            return new Ingredient(competence._IdC, competence._NomC, competence._Image,
                competence._Piege, afficherLogo);
        }

        public override String ToString()
        {
            String s = _Nom;
            if (_EstPiege)
                s += " (piege)";
            return s;
        }
    }
}

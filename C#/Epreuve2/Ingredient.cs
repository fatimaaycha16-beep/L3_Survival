using System;

namespace L3_Survival.Epreuve2;
    /// <summary>
    /// un ingredient du comptoir de l'atelier cv et on a Chaque ingredient represente une competence (Java, Git...) ou un piege
    ///il est cree a partir d'une competence lue dans jeu.xml
    /// </summary>
    public class Ingredient
    { 
        public string Id { get; init; }
        public string Nom { get; init; }
        public string Image { get; init; }
        public bool EstPiege { get; init; }
        // si cest vrai on affiche logo sinon afficher le nom
        public bool AfficherLogo { get; init; }
        /// <summary>
        ///cree un ingredient a partir dune competence lue dans le xml
        /// </summary>
        public Ingredient(string id, string nom, string image, bool estPiege, bool afficherLogo)
        {
            Id = id;
            Nom = nom;
            Image = image;
            EstPiege = estPiege;
            AfficherLogo = afficherLogo;
        }
        /// <summary>
        ///cree un ingredient a partir dune competence lut dans le xml
        /// </summary>
        public static Ingredient DepuisCompetence(JeuData.Competence competence)
        {
            bool afficherLogo = competence._Affichage == JeuData.Competence.TypeAffichage.LOGO;
            return new Ingredient(
                competence._IdC,
                competence._NomC,
                competence._Image,
                competence._Piege,
                afficherLogo
            );
        }
        public override string ToString()
        {
            string libelle = Nom;
            if (EstPiege)
            {
                libelle += "(piege)";
            }
            return libelle;
        }
    }


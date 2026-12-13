using System;
using System.Collections.Generic;

namespace L3_Survival.Epreuve2;
    /// <summary>
    ///resultat de la verification dun CV envoyer pour une commande
    /// </summary>
    public enum ResultatCV { REUSSI, PIEGE, MAUVAIS_INGREDIENTS, PAS_PREPARE, TEMPS_ECOULE }

    //commande associe a une offre avec les competences attendues et le temps restant
    public class CommandeCV
    {
        //intitule du poste
        public String Poste { get; init; }
        //les ingredients demandes par loffre
        public List<Ingredient> IngredientsDemandes { get; init; }
        // temps total et temps restant
        public float TempsTotal { get; init; }
        public float TempsRestant { get; set; }
        public bool EstExpiree => TempsRestant <= 0;

        // entre 0 et 1 pour dessiner la barre de temps
        public float Progression => TempsRestant / TempsTotal;

        public CommandeCV(String poste, List<Ingredient> ingredientsDemandes, float tempsTotal)
        {
            Poste = poste;
            IngredientsDemandes = ingredientsDemandes;
            TempsTotal = tempsTotal;
            TempsRestant = tempsTotal;
        }
        /// <summary>
        ///fait diminuer le temps restant avce un appele a chaque image
        /// </summary>
        public void MettreAJour(float dt)
        {
            TempsRestant -= dt;
            if (TempsRestant < 0){
                TempsRestant = 0;
            }
        }

        /// <summary>
        /// Verifie le cv pose sur la planche par rapport a la commande
        /// </summary>
        public ResultatCV Verifier(PlancheAssemblage planche)
        {
            if (EstExpiree)
            {
                return ResultatCV.TEMPS_ECOULE;
            }
            if (!planche.EstPreparee)
            {
                return ResultatCV.PAS_PREPARE;
            }
            if (planche.ContientPiege())
            {
                return ResultatCV.PIEGE;
            }
            //chaque ingredient demande doit etre sur la planche
            foreach (Ingredient demande in IngredientsDemandes)
            {
                if (!planche.Ingredients.Contains(demande))
                {
                    return ResultatCV.MAUVAIS_INGREDIENTS;
                }
            }
            return ResultatCV.REUSSI;
        }
        
        public override string ToString()
        {
            string s = "Commande "+Poste+ " : ";
            foreach (Ingredient ingredient in IngredientsDemandes)
            {
                s += ingredient.Nom +" ";
            }
            s += "("+(int)TempsRestant +" s)";
            return s;
        }
    }


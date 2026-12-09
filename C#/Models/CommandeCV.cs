using System;
using System.Collections.Generic;

namespace L3_Survival.Models
{
    /// <summary>
    /// Resultat possible quand le joueur sert un CV au recruteur.
    /// </summary>
    public enum ResultatCV { REUSSI, PIEGE, MAUVAIS_INGREDIENTS, PAS_PREPARE, TEMPS_ECOULE }

    /// <summary>
    /// Une commande = une offre (le "ticket" du recruteur) avec les 3 competences
    /// qu'elle demande et le temps restant pour preparer le CV.
    /// </summary>
    public class CommandeCV
    {
        // intitule du poste (ex : "Dev full-stack")
        public String _Poste { get; init; }

        // les ingredients demandes par l'offre
        public List<Ingredient> _IngredientsDemandes { get; init; }

        // temps total et temps restant (en secondes)
        public float _TempsTotal { get; init; }
        public float _TempsRestant { get; private set; }

        public CommandeCV(String poste, List<Ingredient> ingredientsDemandes, float tempsTotal)
        {
            _Poste = poste;
            _IngredientsDemandes = ingredientsDemandes;
            _TempsTotal = tempsTotal;
            _TempsRestant = tempsTotal;
        }

        public bool EstExpiree => _TempsRestant <= 0;

        // entre 0 et 1, pour dessiner la barre de temps
        public float Progression => _TempsRestant / _TempsTotal;

        /// <summary>
        /// Fait diminuer le temps restant (appele a chaque image).
        /// </summary>
        public void MettreAJour(float dt)
        {
            _TempsRestant -= dt;
            if (_TempsRestant < 0)
                _TempsRestant = 0;
        }

        /// <summary>
        /// Verifie le CV pose sur la planche par rapport a la commande.
        /// </summary>
        public ResultatCV Verifier(PlancheAssemblage planche)
        {
            if (EstExpiree)
                return ResultatCV.TEMPS_ECOULE;

            if (!planche._EstPreparee)
                return ResultatCV.PAS_PREPARE;

            if (planche.ContientPiege())
                return ResultatCV.PIEGE;

            // chaque ingredient demande doit etre sur la planche
            foreach (Ingredient demande in _IngredientsDemandes)
            {
                if (!planche._Ingredients.Contains(demande))
                    return ResultatCV.MAUVAIS_INGREDIENTS;
            }

            return ResultatCV.REUSSI;
        }

        public override String ToString()
        {
            String s = "Commande " + _Poste + " : ";
            foreach (Ingredient ingredient in _IngredientsDemandes)
            {
                s += ingredient._Nom + " ";
            }
            s += "(" + (int)_TempsRestant + " s)";
            return s;
        }
    }
}

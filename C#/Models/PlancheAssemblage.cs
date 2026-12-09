using System;
using System.Collections.Generic;

namespace L3_Survival.Models
{
    /// <summary>
    /// La planche d'assemblage : le joueur y pose les ingredients choisis au comptoir.
    /// Elle contient au maximum 3 ingredients. Quand elle est pleine, le joueur doit
    /// d'abord "Preparer" le CV avant de pouvoir le servir.
    /// </summary>
    public class PlancheAssemblage
    {
        public const int TAILLE_MAX = 3;

        private List<Ingredient> _ingredients = new List<Ingredient>();

        // true quand le joueur a clique sur "Preparer"
        public bool _EstPreparee { get; private set; }

        public List<Ingredient> _Ingredients => _ingredients;

        public bool EstPleine => _ingredients.Count >= TAILLE_MAX;

        public bool EstVide => _ingredients.Count == 0;

        /// <summary>
        /// Ajoute un ingredient sur la planche.
        /// Retourne false si la planche est pleine, deja preparee,
        /// ou si l'ingredient y est deja.
        /// </summary>
        public bool Ajouter(Ingredient ingredient)
        {
            if (EstPleine || _EstPreparee)
                return false;

            if (_ingredients.Contains(ingredient))
                return false;

            _ingredients.Add(ingredient);
            return true;
        }

        /// <summary>
        /// Bouton "Preparer" : possible seulement quand la planche est pleine.
        /// </summary>
        public bool Preparer()
        {
            if (!EstPleine)
                return false;

            _EstPreparee = true;
            return true;
        }

        /// <summary>
        /// Bouton poubelle : on vide la planche et on recommence.
        /// </summary>
        public void Vider()
        {
            _ingredients.Clear();
            _EstPreparee = false;
        }

        /// <summary>
        /// Retourne true si au moins un ingredient de la planche est un piege.
        /// </summary>
        public bool ContientPiege()
        {
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient._EstPiege)
                    return true;
            }
            return false;
        }

        public override String ToString()
        {
            String s = "Planche (" + _ingredients.Count + "/" + TAILLE_MAX + ") : ";
            foreach (Ingredient ingredient in _ingredients)
            {
                s += ingredient._Nom + " ";
            }
            if (_EstPreparee)
                s += "[preparee]";
            return s;
        }
    }
}

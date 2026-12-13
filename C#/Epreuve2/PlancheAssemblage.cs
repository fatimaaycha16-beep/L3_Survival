using System;
using System.Collections.Generic;

namespace L3_Survival.Epreuve2;

    /// <summary>
    /// la planche dassemblage  cest ou le joueur y pose les ingredients choisis au comptoir et elle contient au maximum 3 ingredients
    /// </summary>
    public class PlancheAssemblage
    {
        public const int TailleMax = 3;
        private List<Ingredient> _ingredients = new List<Ingredient>();
        public List<Ingredient> Ingredients => _ingredients;
        public bool EstPreparee { get; set; }
        public bool EstPleine => _ingredients.Count >= TailleMax;
        public bool EstVide => _ingredients.Count == 0;

        /// <summary>
        /// ajoute un ingredient sur la planch et Retourne false si la planche est pleine ou deja preparee
        /// ou si l'ingredient y est deja
        /// </summary>
        public bool Ajouter(Ingredient ingredient)
        { 
            if (ingredient == null || EstPleine || EstPreparee){
                return false;
            } 
            if (_ingredients.Contains(ingredient)){
                return false; 
            } 
            _ingredients.Add(ingredient); 
            return true;
        }
        
        /// <summary>
        /// bouton preparer cpossible seulement quand la planche est pleine
        /// </summary>
        public bool Preparer()
        {
            if (!EstPleine)
            {
                return false;
            }
            EstPreparee = true;
            return true;
        }

        /// <summary>
        ///bouton poubelle on vide la planche et on recommence
        /// </summary>
        public void Vider()
        {
            _ingredients.Clear();
            EstPreparee = false;
        }

        /// <summary>
        ///retourne true si au moins un ingredient de la planche est un piege
        /// </summary>
        public bool ContientPiege()
        {
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient.EstPiege){
                    return true; 
                } 
            }
            return false;
        }

        public override string ToString()
        {
            string texte = "Planche (" + _ingredients.Count + "/" + TailleMax + ") : ";
            foreach (Ingredient ingredient in _ingredients)
            {
                texte += ingredient.Nom + " ";
            }

            if (EstPreparee)
            {
                texte += "[préparée]";
            } 
            return texte;
        }
    }
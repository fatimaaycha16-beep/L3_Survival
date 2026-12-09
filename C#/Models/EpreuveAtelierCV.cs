using System;
using System.Collections.Generic;

namespace L3_Survival.Models
{
    /// <summary>
    /// Logique de l'epreuve 2 (atelier CV), sans MonoGame.
    /// Elle contient le comptoir (tous les ingredients), la planche, la commande en cours,
    /// les vies et le nombre de CV servis. La scene MonoGame (World1Trial2Scene) ne fera
    /// qu'afficher cet objet et lui transmettre les clics du joueur.
    /// </summary>
    public class EpreuveAtelierCV
    {
        private readonly Random _hasard = new Random();

        // les ingredients du comptoir (bons + pieges)
        public List<Ingredient> _Comptoir { get; } = new List<Ingredient>();

        public PlancheAssemblage _Planche { get; } = new PlancheAssemblage();

        // commandes qui restent a servir (la premiere est la commande en cours)
        private List<CommandeCV> _commandes = new List<CommandeCV>();

        public int _Vies { get; private set; }
        public int _CVServis { get; private set; }
        public int _CVAServir { get; private set; }

        public CommandeCV CommandeEnCours => _commandes.Count > 0 ? _commandes[0] : null;

        public bool EstGagnee => _CVServis >= _CVAServir;
        public bool EstPerdue => _Vies <= 0;

        public EpreuveAtelierCV(JeuData.AtelierCV atelier, JeuData.Course course, int vies)
        {
            _Vies = vies;
            _CVAServir = atelier._CVAServir;

            // 1) le comptoir : un ingredient par competence du XML
            foreach (JeuData.Competence competence in atelier._Competences.listeCompetence)
            {
                _Comptoir.Add(Ingredient.DepuisCompetence(competence));
            }

            // 2) les commandes : on tire au hasard des offres de la course
            List<JeuData.Offre> offres = new List<JeuData.Offre>(course._Offres.listeOffre);
            for (int i = 0; i < _CVAServir && offres.Count > 0; i++)
            {
                int index = _hasard.Next(offres.Count);
                JeuData.Offre offre = offres[index];
                offres.RemoveAt(index);

                _commandes.Add(CreerCommande(offre, atelier._TempsParCV));
            }
        }

        /// <summary>
        /// Transforme une offre du XML en commande : on retrouve les ingredients
        /// du comptoir qui correspondent aux competences exigees.
        /// </summary>
        private CommandeCV CreerCommande(JeuData.Offre offre, int tempsParCV)
        {
            List<Ingredient> demandes = new List<Ingredient>();
            foreach (JeuData.Exigence exigence in offre.listeExigence)
            {
                Ingredient ingredient = TrouverIngredient(exigence._Competence);
                if (ingredient != null)
                    demandes.Add(ingredient);
            }
            return new CommandeCV(offre._Poste, demandes, tempsParCV);
        }

        private Ingredient TrouverIngredient(String id)
        {
            foreach (Ingredient ingredient in _Comptoir)
            {
                if (ingredient._Id == id)
                    return ingredient;
            }
            return null;
        }

        /// <summary>
        /// A appeler a chaque image : fait descendre le chrono.
        /// Si le temps est ecoule, le CV est rate (une vie en moins).
        /// </summary>
        public void MettreAJour(float dt)
        {
            if (CommandeEnCours == null || EstGagnee || EstPerdue)
                return;

            CommandeEnCours.MettreAJour(dt);
            if (CommandeEnCours.EstExpiree)
            {
                _Vies--;
                CommandeSuivante();
            }
        }

        /// <summary>
        /// Clic sur un ingredient du comptoir.
        /// </summary>
        public bool ChoisirIngredient(Ingredient ingredient)
        {
            return _Planche.Ajouter(ingredient);
        }

        /// <summary>
        /// Bouton "Preparer".
        /// </summary>
        public bool Preparer()
        {
            return _Planche.Preparer();
        }

        /// <summary>
        /// Bouton poubelle.
        /// </summary>
        public void Jeter()
        {
            _Planche.Vider();
        }

        /// <summary>
        /// Bouton "Servir" : on verifie le CV. S'il est bon on compte un CV servi,
        /// sinon on perd une vie. Dans les deux cas on passe a la commande suivante,
        /// sauf si le CV n'etait pas encore prepare (on laisse le joueur continuer).
        /// </summary>
        public ResultatCV Servir()
        {
            ResultatCV resultat = CommandeEnCours.Verifier(_Planche);

            if (resultat == ResultatCV.PAS_PREPARE)
                return resultat;

            if (resultat == ResultatCV.REUSSI)
                _CVServis++;
            else
                _Vies--;

            CommandeSuivante();
            return resultat;
        }

        /// <summary>
        /// Passe a la commande suivante. Si un CV a ete rate, on remet une nouvelle
        /// commande a la fin pour que le joueur puisse quand meme atteindre l'objectif.
        /// </summary>
        private void CommandeSuivante()
        {
            CommandeCV ancienne = _commandes[0];
            _commandes.RemoveAt(0);
            _Planche.Vider();

            if (_commandes.Count + _CVServis < _CVAServir)
            {
                _commandes.Add(new CommandeCV(ancienne._Poste, ancienne._IngredientsDemandes,
                    ancienne._TempsTotal));
            }
        }

        /// <summary>
        /// Test sans graphique (sortie console) : on joue une commande juste,
        /// puis une commande avec un piege.
        /// </summary>
        public static void TestConsole(JeuData.AtelierCV atelier, JeuData.Course course)
        {
            EpreuveAtelierCV epreuve = new EpreuveAtelierCV(atelier, course, 3);
            Console.WriteLine("=== Test de l'atelier CV ===");
            Console.WriteLine(epreuve.CommandeEnCours);

            // CV correct : on met les ingredients demandes, on prepare, on sert
            foreach (Ingredient ingredient in epreuve.CommandeEnCours._IngredientsDemandes)
            {
                epreuve.ChoisirIngredient(ingredient);
            }
            epreuve.Preparer();
            Console.WriteLine(epreuve._Planche);
            Console.WriteLine("Resultat : " + epreuve.Servir());

            // CV avec un piege : 2 bons ingredients + 1 piege
            Console.WriteLine(epreuve.CommandeEnCours);
            epreuve.ChoisirIngredient(epreuve.CommandeEnCours._IngredientsDemandes[0]);
            epreuve.ChoisirIngredient(epreuve.CommandeEnCours._IngredientsDemandes[1]);
            foreach (Ingredient ingredient in epreuve._Comptoir)
            {
                if (ingredient._EstPiege)
                {
                    epreuve.ChoisirIngredient(ingredient);
                    break;
                }
            }
            epreuve.Preparer();
            Console.WriteLine(epreuve._Planche);
            Console.WriteLine("Resultat : " + epreuve.Servir());

            Console.WriteLine("Vies : " + epreuve._Vies + " | CV servis : " + epreuve._CVServis
                              + "/" + epreuve._CVAServir);
        }
    }
}

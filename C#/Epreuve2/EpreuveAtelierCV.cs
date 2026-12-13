using System;
using System.Collections.Generic;

namespace L3_Survival.Epreuve2;

    /// <summary>
    /// Logique de l'epreuve 2 elle contient le comptoir et la planche et la commande en cours
    ///les vies et le nombre de CV servis 
    /// </summary>
    public class EpreuveAtelierCV
    {
        private readonly Random _hasard = new Random();
        // commandes qui restent a servir cest la premiere est la commande en cours
        private List<CommandeCV> _commandes = new List<CommandeCV>();

        //les ingredients du comptoir 
        private List<Ingredient> _comptoir = new List<Ingredient>();
        private PlancheAssemblage _planche = new PlancheAssemblage();
        private int _vies;
        private int _cvServis;
        private int _cvAServir;

        public List<Ingredient> Comptoir=> _comptoir;
        public PlancheAssemblage Planche=> _planche;
        public int Vies=> _vies;
        public int CVServis=> _cvServis;
        public int CVAServir=> _cvAServir;
        public CommandeCV CommandeEnCours
        {
            get
            {
                if (_commandes.Count > 0)
                {
                    return _commandes[0];
                } 
                return null;
            }
        }
        public bool EstGagnee=> _cvServis >= _cvAServir;
        public bool EstPerdue=> _vies <= 0;
        public EpreuveAtelierCV(JeuData.AtelierCV atelier, JeuData.Course course, int vies)
        {
            _vies = vies;
            _cvAServir = atelier._CVAServir;

            //le comptoir est un ingredient par competence du xml
            foreach (JeuData.Competence competence in atelier._Competences.listeCompetence)
            {
                _comptoir.Add(Ingredient.DepuisCompetence(competence));
            }

            //les commandes on tire au hasard des offres de la course
            List<JeuData.Offre> offres = new List<JeuData.Offre>(course._Offres.listeOffre);
            for (int i = 0; i < _cvAServir && offres.Count > 0; i++)
            {
                int index = _hasard.Next(offres.Count);
                JeuData.Offre offre = offres[index];
                offres.RemoveAt(index);
                _commandes.Add(CreerCommande(offre, atelier._TempsParCV));
            }
        }
        /// <summary>
        ///transforme une offre du XML en commande on retrouve les ingredients du comptoir qui correspondent aux competences exigees
        /// </summary>
        private CommandeCV CreerCommande(JeuData.Offre offre, int tempsParCV)
        {
            List<Ingredient> demandes = new List<Ingredient>();
            foreach (JeuData.Exigence exigence in offre.listeExigence)
            {
                Ingredient ingredient = TrouverIngredient(exigence._Competence);
                if (ingredient != null)
                {
                    demandes.Add(ingredient);
                }
            }
            return new CommandeCV(offre._Poste, demandes, tempsParCV);
        }
        private Ingredient TrouverIngredient(string id)
        {
            foreach (Ingredient ingredient in _comptoir)
            {
                if (ingredient.Id == id)
                    return ingredient;
            }
            return null;
        }
        /// <summary>
        ///a appeler a chaque image et fait descendre le chrono si le temps est ecoule le CV est rate 
        /// </summary>
        public void MettreAJour(float dt)
        {
            if (CommandeEnCours == null || EstGagnee || EstPerdue)
            {
                return;
            }
            CommandeEnCours.MettreAJour(dt);
            if (CommandeEnCours.EstExpiree)
            {
                _vies--;
                CommandeSuivante();
            }
        }
        // Clic sur un ingredient du comptoir
        public bool ChoisirIngredient(Ingredient ingredient)
        {
            return _planche.Ajouter(ingredient);
        }
        // Bouton Preparer
        public bool Preparer()
        {
            return _planche.Preparer();
        }
        // Bouton poubelle
        public void Jeter()
        {
            _planche.Vider();
        }

        /// <summary>
        /// Bouton Servir on verifie le cv S'il est bon on compte un CV serv sinon on perd une vie Dans les deux cas on passe a la commande suivante
        /// sauf si le CV n'etait pas encore prepare on laisse le joueur continuer
        /// </summary>
        public ResultatCV Servir()
        {
            ResultatCV resultat = CommandeEnCours.Verifier(_planche);

            if (resultat == ResultatCV.PAS_PREPARE)
                return resultat;

            if (resultat == ResultatCV.REUSSI)
            {
                _cvServis++;
            }
            else {
                _vies--; 
            }
            CommandeSuivante();
            return resultat;
        }
        /// <summary>
        /// Passe a la commande suivante Si un CV a ete rate on remet une nouvelle
        /// commande a la fin pour que le joueur puisse quand meme atteindre lobjectif
        /// </summary>
        private void CommandeSuivante()
        {
            CommandeCV ancienne = _commandes[0];
            _commandes.RemoveAt(0);
            _planche.Vider();

            if (_commandes.Count + _cvServis < _cvAServir)
            {
                _commandes.Add(new CommandeCV(ancienne.Poste, ancienne.IngredientsDemandes,
                    ancienne.TempsTotal));
            }
        }
        /// <summary>
        ///test sans graphique sortie console on joue une commande juste
        /// puis une commande avec un piege
        /// </summary>
        public static void TestConsole(JeuData.AtelierCV atelier, JeuData.Course course)
        {
            EpreuveAtelierCV epreuve = new EpreuveAtelierCV(atelier, course, 3);
            Console.WriteLine(" Test de l'atelier CV ");
            Console.WriteLine(epreuve.CommandeEnCours);
            //cv correct on met les ingredients demandes on prepare on sert
            foreach (Ingredient ingredient in epreuve.CommandeEnCours.IngredientsDemandes)
            {
                epreuve.ChoisirIngredient(ingredient);
            }
            epreuve.Preparer();
            Console.WriteLine(epreuve.Planche);
            Console.WriteLine("Resultat: " + epreuve.Servir());

            //cv avec un piege 2 bons ingredients et 1 piege
            Console.WriteLine(epreuve.CommandeEnCours);
            epreuve.ChoisirIngredient(epreuve.CommandeEnCours.IngredientsDemandes[0]);
            epreuve.ChoisirIngredient(epreuve.CommandeEnCours.IngredientsDemandes[1]);
            foreach (Ingredient ingredient in epreuve.Comptoir)
            {
                if (ingredient.EstPiege)
                {
                    epreuve.ChoisirIngredient(ingredient);
                    break;
                }
            }
            epreuve.Preparer();
            Console.WriteLine(epreuve.Planche);
            Console.WriteLine("Resultat: "+ epreuve.Servir());

            Console.WriteLine("Vies: "+epreuve.Vies +" | CV servis : "+epreuve.CVServis + "/" + epreuve.CVAServir);
        }
    }
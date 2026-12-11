using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace L3_Survival.Models
{
    /// <summary>
    /// Ce qui peut se passer pendant une image de l'entretien
    /// (la scene s'en sert pour afficher un message).
    /// </summary>
    public enum EvenementEntretien { AUCUN, COMPETENCE_ATTRAPEE, PIEGE_ATTRAPE, COMPETENCE_RATEE }

    /// <summary>
    /// Logique de l'epreuve 3 (l'entretien final), sans affichage.
    /// Des competences tombent du haut de l'ecran, le joueur (le chat) se deplace
    /// en bas pour les attraper.
    ///   - bonne competence attrapee : +1 jauge
    ///   - bonne competence ratee    : -1 jauge
    ///   - piege attrape             : -1 jauge et -1 vie
    /// Victoire : jauge pleine (recruteur convaincu). Defaite : plus de vies.
    /// </summary>
    public class EpreuveEntretien
    {
        // dimensions de la zone de jeu
        public const int LARGEUR = 1280;
        public const int SOL_Y = 650;
        public const int TAILLE_OBJET = 90;
        private const float VITESSE_JOUEUR = 520f;

        private readonly Random _hasard = new Random();

        private List<Ingredient> _bonnesCompetences = new List<Ingredient>();
        private List<Ingredient> _pieges = new List<Ingredient>();

        public List<ObjetTombant> _Objets { get; } = new List<ObjetTombant>();

        // le joueur est lui aussi une Entity (on utilise Touche() pour les collisions)
        public Entity _Joueur { get; private set; }

        public Recruteur _Recruteur { get; private set; }
        public int _Vies { get; private set; }

        // derniere competence concernee par un evenement (pour le message)
        public Ingredient _DernierIngredient { get; private set; }

        private float _vitesseChute;
        private float _delaiApparition;   // en secondes
        private float _chronoApparition;

        public bool EstGagnee => _Recruteur.EstConvaincu;
        public bool EstPerdue => _Vies <= 0;

        public EpreuveEntretien(JeuData.Entretien entretien, JeuData.AtelierCV atelier, int vies)
        {
            _Vies = vies;
            _Recruteur = new Recruteur(entretien._Recruteur);
            _vitesseChute = entretien._VitesseChute;
            _delaiApparition = entretien._DelaiApparition / 1000f;

            // les competences qui tombent sont celles de l'atelier CV (memes images)
            foreach (JeuData.Competence competence in atelier._Competences.listeCompetence)
            {
                Ingredient ingredient = Ingredient.DepuisCompetence(competence);
                if (ingredient._EstPiege)
                    _pieges.Add(ingredient);
                else
                    _bonnesCompetences.Add(ingredient);
            }

            // le joueur : une boite de 90 x 60 posee sur le sol, au milieu de l'ecran
            // (texture null : la scene dessine elle-meme le chat)
            _Joueur = new Entity(null, new Vector2(LARGEUR / 2 - 45, SOL_Y - 60), 90, 60);
        }

        /// <summary>
        /// Deplace le joueur : direction = -1 (gauche), 0 (immobile) ou +1 (droite).
        /// </summary>
        public void DeplacerJoueur(int direction, float dt)
        {
            float x = _Joueur.Position.X + direction * VITESSE_JOUEUR * dt;
            x = MathHelper.Clamp(x, 0, LARGEUR - _Joueur.Width);
            _Joueur.Position = new Vector2(x, _Joueur.Position.Y);
        }

        /// <summary>
        /// A appeler a chaque image : fait apparaitre, tomber et verifie les objets.
        /// Retourne ce qui s'est passe (pour que la scene affiche un message).
        /// </summary>
        public EvenementEntretien MettreAJour(GameTime gameTime)
        {
            EvenementEntretien evenement = EvenementEntretien.AUCUN;
            if (EstGagnee || EstPerdue)
                return evenement;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // 1) apparition d'un nouvel objet a intervalle regulier
            _chronoApparition += dt;
            if (_chronoApparition >= _delaiApparition)
            {
                _chronoApparition = 0;
                FaireTomberObjet();
            }

            // 2) chute + collisions (on parcourt la liste a l'envers pour pouvoir supprimer)
            for (int i = _Objets.Count - 1; i >= 0; i--)
            {
                ObjetTombant objet = _Objets[i];
                objet.Update(gameTime); // methode heritee de Entity

                if (objet.Touche(_Joueur))
                {
                    _DernierIngredient = objet._Ingredient;
                    if (objet.EstPiege)
                    {
                        _Vies--;
                        _Recruteur.Decevoir();
                        evenement = EvenementEntretien.PIEGE_ATTRAPE;
                    }
                    else
                    {
                        _Recruteur.Satisfaire();
                        evenement = EvenementEntretien.COMPETENCE_ATTRAPEE;
                    }
                    _Objets.RemoveAt(i);
                }
                else if (objet.AToucheLeSol(SOL_Y))
                {
                    // un piege qui tombe par terre ne coute rien, une bonne competence ratee si
                    if (!objet.EstPiege)
                    {
                        _DernierIngredient = objet._Ingredient;
                        _Recruteur.Decevoir();
                        evenement = EvenementEntretien.COMPETENCE_RATEE;
                    }
                    _Objets.RemoveAt(i);
                }
            }

            return evenement;
        }

        /// <summary>
        /// Cree un objet en haut de l'ecran a une position X au hasard.
        /// 65 % de chances d'avoir une bonne competence, 35 % un piege.
        /// </summary>
        private void FaireTomberObjet()
        {
            Ingredient ingredient;
            if (_hasard.NextDouble() < 0.65)
                ingredient = _bonnesCompetences[_hasard.Next(_bonnesCompetences.Count)];
            else
                ingredient = _pieges[_hasard.Next(_pieges.Count)];

            float x = _hasard.Next(40, LARGEUR - 40 - TAILLE_OBJET);
            _Objets.Add(new ObjetTombant(ingredient, x, -TAILLE_OBJET, TAILLE_OBJET, _vitesseChute));
        }

        /// <summary>
        /// Test sans graphique (sortie console) : on fait varier la jauge du recruteur
        /// et on affiche son humeur a chaque fois.
        /// </summary>
        public static void TestConsole(JeuData.Entretien entretien)
        {
            Console.WriteLine("=== Test du recruteur ===");
            Recruteur recruteur = new Recruteur(entretien._Recruteur);
            Console.WriteLine(recruteur);
            for (int i = 0; i < recruteur._JaugeMax; i++)
            {
                recruteur.Satisfaire();
                Console.WriteLine(recruteur);
            }
            recruteur.Decevoir();
            Console.WriteLine("Apres un piege : " + recruteur);
            Console.WriteLine("Convaincu ? " + recruteur.EstConvaincu);
        }
    }
}

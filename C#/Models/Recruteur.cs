using System;

namespace L3_Survival.Models
{
    /// <summary>
    /// Le recruteur de l'entretien final.
    /// Il possede une jauge de satisfaction (0 a JaugeMax). Son humeur n'est pas stockee :
    /// elle est CALCULEE a partir de la jauge et des seuils lus dans jeu.xml.
    ///   0 a 3  : enerve
    ///   4 a 7  : neutre / curieux
    ///   8 a 10 : conquis
    /// </summary>
    public class Recruteur
    {
        public int _Jauge { get; private set; }
        public int _JaugeMax { get; init; }
        public int _SeuilNeutre { get; init; }
        public int _SeuilConquis { get; init; }

        public Recruteur(JeuData.Recruteur donnees)
        {
            _Jauge = 0;
            _JaugeMax = donnees._JaugeMax;
            _SeuilNeutre = donnees._SeuilNeutre;
            _SeuilConquis = donnees._SeuilConquis;
        }

        /// <summary>
        /// Humeur actuelle, deduite de la jauge (propriete calculee).
        /// </summary>
        public JeuData.Recruteur.TypeHumeur Humeur
        {
            get
            {
                if (_Jauge >= _SeuilConquis)
                    return JeuData.Recruteur.TypeHumeur.CONQUIS;
                if (_Jauge >= _SeuilNeutre)
                    return JeuData.Recruteur.TypeHumeur.NEUTRE;
                return JeuData.Recruteur.TypeHumeur.ENERVE;
            }
        }

        // entre 0 et 1, pour dessiner la jauge
        public float Progression => (float)_Jauge / _JaugeMax;

        public bool EstConvaincu => _Jauge >= _JaugeMax;

        /// <summary>
        /// Une bonne competence a ete attrapee : +1 (sans depasser le maximum).
        /// </summary>
        public void Satisfaire()
        {
            _Jauge = Math.Min(_JaugeMax, _Jauge + 1);
        }

        /// <summary>
        /// Piege attrape ou competence ratee : -1 (sans descendre sous 0).
        /// </summary>
        public void Decevoir()
        {
            _Jauge = Math.Max(0, _Jauge - 1);
        }

        public override String ToString()
        {
            return "Recruteur : jauge " + _Jauge + "/" + _JaugeMax + " -> " + Humeur;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace L3_Survival;

// Classe racine du xml jeu
[Serializable]
[XmlRoot("jeu", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
public class JeuData{
    // namespace du XML (le meme que dans jeu.xsd). Il doit etre donne a chaque classe
    // pour que les xsi:type="j:Course", "j:AtelierCV"... soient reconnus a la lecture.
    public const String NS = "http://www.univ-grenoble-alpes.fr/l3miage/jeu";

    [XmlElement("titre")] public String _Titre{ get; set; }

    // vies de départ entre 0 et 3
    private int _viesInitiales;
    [XmlElement("viesInitiales")]
    public int _ViesInitiales{
        get { return _viesInitiales; }
        set {
            if(value < 0 || value > 3){
                throw new ArgumentException("Les vies doivent étre entre 0 et 3");
            }
            _viesInitiales = value;
        }
    }
    [XmlElement("monde")] public List<Monde> listeMonde { get; set; }

    public JeuData() {
        _Titre = String.Empty;
        _viesInitiales = 3;
        listeMonde = new List<Monde>();
    }

    // Représente un monde et autorise la sous classe MondeExamens(pour exprimer l'heritage avec xmlinclude)
    [XmlInclude(typeof(MondeExamens))]
    [XmlType(Namespace = NS)]
    public class Monde {
        [XmlAttribute("numero")] public int _Numero { get; set; }
        [XmlElement("nomM")] public String _NomM { get; set; }
        [XmlElement("epreuve")] public List<Epreuve> listeEpreuve { get; set; }

        public Monde() {
            _NomM = String.Empty;
            listeEpreuve = new List<Epreuve>();
        }
    }
    
    // Monde2(examen) hérite de monde (la salle examen est prevu et sera ajoutée a l'étape 2)
    [XmlType(Namespace = NS)]
    public class MondeExamens : Monde {
    }

    // Classe abstraite epreuve commune à toutes les épreuves
    [XmlInclude(typeof(Course))]
    [XmlInclude(typeof(AtelierCV))]
    [XmlInclude(typeof(EpreuveExamen))]
    [XmlInclude(typeof(Entretien))]
    [XmlType(Namespace = NS)]
    public abstract class Epreuve {
        // idE est seuelement en lecture (init) et fait 2 chiffres
        private String _idE;
        [XmlAttribute("idE")]
        public String _IdE {
            get { return _idE; }
            init{
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id)) {
                    throw new ArgumentException("L'identifiant doit étre composé de 2 chiffres");
                }
                _idE = value;
            }
        }
        [XmlElement("nomE")] public String _NomE { get; set; }
        [XmlElement("ordre")] public int _Ordre { get; set; }
        [XmlElement("intro")] public String _Intro { get; set; }

        public Epreuve() {
            _idE = String.Empty;
            _NomE = String.Empty;
            _Intro = String.Empty;
        }
    }

    // premiere épreuve(la course) (seuils de vitesse , offres , obstacle)
    [XmlType(Namespace = NS)]
    public class Course : Epreuve {
        private int _offresMin;
        [XmlElement("offresMin")]
        public int _OffresMin {
            get{ return _offresMin; }
            set{
                if (value < 0){
                    throw new ArgumentException("Valeur négative");
                }
                _offresMin = value;
            }
        }

        private int _seuilVitesse2;
        [XmlElement("seuilVitesse2")]
        public int _SeuilVitesse2{
            get{ return _seuilVitesse2; }
            set{
                if (value < 0){
                    throw new ArgumentException("Valeur négative");
                }
                _seuilVitesse2 = value;
            }
        }

        private int _seuilVitesse3;
        [XmlElement("seuilVitesse3")]
        public int _SeuilVitesse3 {
            get{ return _seuilVitesse3; }
            set{
                if (value < 0){ 
                    throw new ArgumentException("Valeur négative");
                }
                _seuilVitesse3 = value;
            }
        }

        [XmlElement("offres")] public Offres _Offres{ get; set; }
        [XmlElement("obstacles")] public Obstacles _Obstacles{ get; set; }

        public Course() {
            _offresMin = 3;
            _seuilVitesse2 = 3;
            _seuilVitesse3 = 6;
            _Offres = new Offres();
            _Obstacles = new Obstacles();
        }
    }
    
    // Conteneur de la liste d'offres
    [XmlType(Namespace = NS)]
    public class Offres{
        [XmlElement("offre")] public List<Offre> listeOffre { get; set; }

        public Offres() {
            listeOffre = new List<Offre>();
        }
    }

    [XmlType(Namespace = NS)]
    public class Offre {
        private String _idO;
        [XmlAttribute("idO")]
        public String _IdO {
            get{ return _idO; }
            init{
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id)) {
                    throw new ArgumentException("L'identifiant doit etre composé de 2 chiffres");
                }
                _idO = value;
            }
        }

        [XmlElement("poste")] public String _Poste { get; set; }
        [XmlElement("exigence")] public List<Exigence> listeExigence { get; set; }

        public Offre() {
            _idO = String.Empty;
            _Poste = String.Empty;
            listeExigence = new List<Exigence>();
        }
    }

    // Compétence exigée sur une offre
    [XmlType(Namespace = NS)]
    public class Exigence {
        [XmlAttribute("competence")] public String _Competence { get; set; }

        public Exigence() {
            _Competence = String.Empty;
        }
    }

    // Conteneur de la liste d'obstacles
    [XmlType(Namespace = NS)]
    public class Obstacles {
        [XmlElement("obstacle")] public List<Obstacle> listeObstacle { get; set; }

        public Obstacles() {
            listeObstacle = new List<Obstacle>();
        }
    }
    
    //enumeration du type obstacle( soit beug soit dossier)
    [XmlType(Namespace = NS)]
    public class Obstacle {
        [XmlAttribute("type")] public TypeObstacle _Type { get; set; }

        public enum TypeObstacle {
            [XmlEnum("dossier")] DOSSIER,
            [XmlEnum("bug")] BUG
        }
    }

    // deuxieme épreuve (l'atelier CV) : temps par CV, nombre de CV a servir et competences (= ingredients)
    [XmlType(Namespace = NS)]
    public class AtelierCV : Epreuve {
        private int _tempsParCV;
        [XmlElement("tempsParCV")]
        public int _TempsParCV {
            get{ return _tempsParCV; }
            set{
                if (value <= 0){
                    throw new ArgumentException("Le temps par CV doit etre positif");
                }
                _tempsParCV = value;
            }
        }

        private int _cvAServir;
        [XmlElement("cvAServir")]
        public int _CVAServir {
            get{ return _cvAServir; }
            set{
                if (value <= 0){
                    throw new ArgumentException("Il faut au moins 1 CV a servir");
                }
                _cvAServir = value;
            }
        }

        [XmlElement("competences")] public Competences _Competences { get; set; }

        public AtelierCV() {
            _tempsParCV = 30;
            _cvAServir = 3;
            _Competences = new Competences();
        }

        // retrouve une competence a partir de son identifiant (ex: "01"), null si elle n'existe pas
        public Competence TrouverCompetence(String idC) {
            foreach (Competence c in _Competences.listeCompetence) {
                if (c._IdC == idC) {
                    return c;
                }
            }
            return null;
        }

        public override string ToString() {
            String s = "Atelier CV : " + _TempsParCV + " s par CV, " + _CVAServir + " CV a servir\n";
            foreach (Competence c in _Competences.listeCompetence) {
                s += "  - " + c + "\n";
            }
            return s;
        }
    }

    // Conteneur de la liste des competences
    [XmlType(Namespace = NS)]
    public class Competences {
        [XmlElement("competence")] public List<Competence> listeCompetence { get; set; }

        public Competences() {
            listeCompetence = new List<Competence>();
        }
    }

    // Une competence = un ingredient du comptoir (bon ingredient ou piege)
    [XmlType(Namespace = NS)]
    public class Competence {
        private String _idC;
        [XmlAttribute("idC")]
        public String _IdC {
            get{ return _idC; }
            init{
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id)) {
                    throw new ArgumentException("L'identifiant doit etre composé de 2 chiffres");
                }
                _idC = value;
            }
        }

        // true si c'est un ingredient piege (Procrastination, Malbouffe...)
        [XmlAttribute("piege")] public bool _Piege { get; set; }

        // l'ingredient est affiche soit avec son logo, soit avec son nom
        [XmlAttribute("affichage")] public TypeAffichage _Affichage { get; set; }

        [XmlElement("nomC")] public String _NomC { get; set; }

        // nom du fichier image (sans .png) dans Content/Assets/Ingredients
        [XmlElement("image")] public String _Image { get; set; }

        public enum TypeAffichage {
            [XmlEnum("logo")] LOGO,
            [XmlEnum("nom")] NOM
        }

        public Competence() {
            _idC = String.Empty;
            _NomC = String.Empty;
            _Image = String.Empty;
        }

        public override string ToString() {
            String s = _IdC + " " + _NomC + " (" + _Affichage + ")";
            if (_Piege) {
                s += " PIEGE";
            }
            return s;
        }
    }

    [XmlType(Namespace = NS)]
    public class EpreuveExamen : Epreuve {
    }

    // troisieme épreuve (l'entretien final) : le recruteur, la vitesse de chute et le rythme d'apparition
    [XmlType(Namespace = NS)]
    public class Entretien : Epreuve {
        [XmlElement("recruteur")] public Recruteur _Recruteur { get; set; }

        private int _vitesseChute;
        [XmlElement("vitesseChute")]
        public int _VitesseChute {
            get{ return _vitesseChute; }
            set{
                if (value <= 0){
                    throw new ArgumentException("La vitesse de chute doit etre positive");
                }
                _vitesseChute = value;
            }
        }

        private int _delaiApparition;
        [XmlElement("delaiApparition")]
        public int _DelaiApparition {
            get{ return _delaiApparition; }
            set{
                if (value <= 0){
                    throw new ArgumentException("Le delai d'apparition doit etre positif");
                }
                _delaiApparition = value;
            }
        }

        public Entretien() {
            _Recruteur = new Recruteur();
            _vitesseChute = 180;
            _delaiApparition = 900;
        }

        public override string ToString() {
            return "Entretien : vitesse " + _VitesseChute + " px/s, une competence toutes les "
                   + _DelaiApparition + " ms\n  " + _Recruteur;
        }
    }

    // le recruteur de l'entretien : sa jauge et son humeur de depart
    [XmlType(Namespace = NS)]
    public class Recruteur {
        [XmlElement("jaugeMax")] public int _JaugeMax { get; set; }
        [XmlElement("humeur")] public TypeHumeur _Humeur { get; set; }
        [XmlElement("seuilNeutre")] public int _SeuilNeutre { get; set; }
        [XmlElement("seuilConquis")] public int _SeuilConquis { get; set; }

        public enum TypeHumeur {
            [XmlEnum("enerve")] ENERVE,
            [XmlEnum("neutre")] NEUTRE,
            [XmlEnum("conquis")] CONQUIS
        }

        public Recruteur() {
            _JaugeMax = 10;
            _Humeur = TypeHumeur.ENERVE;
            _SeuilNeutre = 4;
            _SeuilConquis = 8;
        }

        public override string ToString() {
            return "Recruteur : jauge max " + _JaugeMax + ", humeur de depart " + _Humeur
                   + " (neutre a " + _SeuilNeutre + ", conquis a " + _SeuilConquis + ")";
        }
    }

    public override string ToString() {
        String s = "";
        s += "Jeu: "+ _Titre + " (" + _ViesInitiales +" vies)\n";
        s += "Mondes: " + listeMonde.Count +"\n";
        return s;
    }
}
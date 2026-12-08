using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace L3_Survival;

// Classe racine du xml jeu
[Serializable]
[XmlRoot("jeu", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
public class JeuData{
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
    [XmlType("MondeExamens", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class MondeExamens : Monde {
    }

    // Classe abstraite epreuve commune à toutes les épreuves
    [XmlInclude(typeof(Course))]
    [XmlInclude(typeof(AtelierCV))]
    [XmlInclude(typeof(EpreuveExamen))]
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
    [XmlType("Course", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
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
    public class Offres{
        [XmlElement("offre")] public List<Offre> listeOffre { get; set; }

        public Offres() {
            listeOffre = new List<Offre>();
        }
    }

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
    public class Exigence {
        [XmlAttribute("competence")] public String _Competence { get; set; }

        public Exigence() {
            _Competence = String.Empty;
        }
    }

    // Conteneur de la liste d'obstacles
    public class Obstacles {
        [XmlElement("obstacle")] public List<Obstacle> listeObstacle { get; set; }

        public Obstacles() {
            listeObstacle = new List<Obstacle>();
        }
    }
    
    //enumeration du type obstacle( soit beug soit dossier)
    public class Obstacle {
        [XmlAttribute("type")] public TypeObstacle _Type { get; set; }

        public enum TypeObstacle {
            [XmlEnum("dossier")] DOSSIER,
            [XmlEnum("bug")] BUG
        }
    }

    //étape 2 et 3 classes vides pour l'instant (elles doivent exister sinon jeu.xml ne peut pas être lu)
    [XmlType("AtelierCV", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class AtelierCV : Epreuve {
    }
    
    [XmlType("EpreuveExamen", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class EpreuveExamen : Epreuve {
    }

    public override string ToString() {
        String s = "";
        s += "Jeu: "+ _Titre + " (" + _ViesInitiales +" vies)\n";
        s += "Mondes: " + listeMonde.Count +"\n";
        return s;
    }
}
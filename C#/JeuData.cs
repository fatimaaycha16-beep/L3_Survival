using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace L3_Survival;

//classe racine du xml jeu
[Serializable]
[XmlRoot("jeu", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
public class JeuData{
    [XmlElement("titre")] public string _Titre{ get; set; }

    //vies de départ entre 0 et 3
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
        _Titre = string.Empty;
        _viesInitiales = 3;
        listeMonde = new List<Monde>();
    }

    //représente un monde et autorise la sous classe MondeExamens(pour exprimer l'heritage avec xmlinclude)
    [XmlInclude(typeof(MondeExamens))]
    public class Monde {
        [XmlAttribute("numero")] public int _Numero { get; set; }
        [XmlElement("nomM")] public string _NomM { get; set; }
        [XmlElement("epreuve")] public List<Epreuve> listeEpreuve { get; set; }

        public Monde() {
            _NomM = string.Empty;
            listeEpreuve = new List<Epreuve>();
        }
    }
    
    //monde2(examen) hérite de monde(la salle examen est prevu et sera ajoutée a l'étape 2)
    [XmlType("MondeExamens", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class MondeExamens : Monde {
    }

    //classe abstraite epreuve commune à toutes les épreuves
    [XmlInclude(typeof(Course))]
    [XmlInclude(typeof(AtelierCV))]
    [XmlInclude(typeof(EpreuveExamen))]
    public abstract class Epreuve {
        // idE est seuelement en lecture (init) et fait 2 chiffres
        private string _idE;
        [XmlAttribute("idE")]
        public string _IdE {
            get { return _idE; }
            init{
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id)) {
                    throw new ArgumentException("l'identifiant doit étre composé de 2 chiffres");
                }
                _idE = value;
            }
        }
        [XmlElement("nomE")] public string _NomE { get; set; }
        [XmlElement("ordre")] public int _Ordre { get; set; }
        [XmlElement("intro")] public string _Intro { get; set; }

        public Epreuve() {
            _idE = string.Empty;
            _NomE = string.Empty;
            _Intro = string.Empty;
        }
    }

    //premiere épreuve(la course) (seuils de vitesse, offres, obstacle)
    [XmlType("Course", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class Course : Epreuve {
        private int _offresMin;
        [XmlElement("offresMin")]
        public int _OffresMin {
            get{ return _offresMin; }
            set{
                if (value < 0){
                    throw new ArgumentException("valeur négative");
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
    
    //conteneur de la liste d'offres
    public class Offres{
        [XmlElement("offre")] public List<Offre> listeOffre { get; set; }

        public Offres() {
            listeOffre = new List<Offre>();
        }
    }

    public class Offre 
    {
        private string _idO;
        [XmlAttribute("idO")]
        public string _IdO 
        {
            get{ return _idO; }
            init
            {
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id))
                {
                    throw new ArgumentException("L'identifiant doit etre composé de 2 chiffres");
                }
                _idO = value;
            }
        }

        [XmlElement("poste")] public string _Poste { get; set; }
        [XmlElement("exigence")] public List<Exigence> listeExigence { get; set; }

        public Offre() {
            _idO = string.Empty;
            _Poste = string.Empty;
            listeExigence = new List<Exigence>();
        }
    }

    //compétence exigée sur une offre
    public class Exigence {
        [XmlAttribute("competence")] public string _Competence { get; set; }

        public Exigence() {
            _Competence = string.Empty;
        }
    }

    //conteneur de la liste d'obstacles
    public class Obstacles {
        [XmlElement("obstacle")] public List<Obstacle> listeObstacle { get; set; }

        public Obstacles() {
            listeObstacle = new List<Obstacle>();
        }
    }
    
    //enumeration du type obstacle(soit beug soit dossier)
    public class Obstacle {
        [XmlAttribute("type")] public TypeObstacle _Type { get; set; }

        public enum TypeObstacle {
            [XmlEnum("dossier")] DOSSIER,
            [XmlEnum("bug")] BUG
        }
    }
    
    //conteneur de la liste de compétences
    public class Competences {
        [XmlElement("competence")] public List<Competence> listeCompetence{ get; set; }
        public Competences() {
            listeCompetence = new List<Competence>();
        }
    }

    //son id doit respecter l xsd, enumeration de type daffichage des competences: soit par image(logo) soit par son nom
    public class Competence
    {
        private string _idC;
        [XmlAttribute("idC")]
        public string _IdC
        {
            get { return _idC; }
            init
            {
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id))
                {
                    throw new ArgumentException("l'identifiant doit faire 2 chiffres");
                }
                _idC = value;
            }
        }

        [XmlAttribute("piege")] public bool _Piege { get; set; }
        [XmlAttribute("affichage")] public TypeAffichage _Affichage { get; set; }
        [XmlIgnore] public string _Image {
            //pour ne pas toucher au xml/xsd on identifie l image affichee a partie du nom de la competence(tolower psq les noms des images sont en miniscules)
            get { return _NomC.ToLower(); }
        }
        [XmlElement("nomC")] public string _NomC { get; set; }

        public Competence()
        {
            _idC = string.Empty;
            _NomC = string.Empty;
        }

        public enum TypeAffichage
        {
            [XmlEnum("logo")] LOGO,
            [XmlEnum("nom")] NOM
        }
    }

    //2 eme etape: atelier CV 
    [XmlType("AtelierCV", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class AtelierCV : Epreuve {
        private int _tempsParCV;
        [XmlElement("tempsParCV")]
        public int _TempsParCV {
            get{ return _tempsParCV; }
            set{
                if (value < 0)
                { 
                    throw new ArgumentException("valeur négative");
                }
                _tempsParCV = value;
            }
        }
        //nombre de CV a servir pas dans l xml, fixé ici
        [XmlIgnore] public int _CVAServir { get; set; }
        [XmlElement("competences")] public Competences _Competences { get; set; }
        public AtelierCV() {
            _tempsParCV = 30;
            _CVAServir = 3;
            _Competences = new Competences();
        }
    }
    
    //étape 3 classe vide pour l'instant(elle doit exister sinon jeu.xml ne peut pas etre lu)
    [XmlType("EpreuveExamen", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class EpreuveExamen : Epreuve {
        
    }

    public override string ToString() {
        string s = "";
        s += "Jeu: "+ _Titre + " (" + _ViesInitiales +" vies)\n";
        s += "Mondes: " + listeMonde.Count +"\n";
        return s;
    }
}
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace L3_Survival;

// Classe racine du xml joueur (profil et historique des parties)
[Serializable]
[XmlRoot("joueur", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/joueur")]
public class JoueurData{

    // lecture seule
    private String _idJ;
    [XmlAttribute("idJ")]
    public String _IdJ{
        get{ return _idJ; }
        init{
            if (value == null || value.Length != 2 || !int.TryParse(value, out int id)){
                throw new ArgumentException("L'identifiant doit faire 2 chiffres"); }
            _idJ = value;
        }
    }
    
    [XmlElement("pseudo")] public String _Pseudo{ get; set; }
    [XmlElement("parties")] public Parties _Parties{ get; set; }

    public JoueurData(){
        _idJ = String.Empty;
        _Pseudo = String.Empty;
        _Parties = new Parties();
    }

    public class Parties{
        [XmlElement("partie")] public List<Partie> listePartie { get; set; }

        public Parties(){
            listePartie = new List<Partie>();
        }
    }

    public class Partie{
        public enum Statut {
            [XmlEnum("enCours")] ENCOURS,
            [XmlEnum("terminee")] TERMINEE,
            [XmlEnum("abandonnee")] ABANDONNEE
        }

        // identifiant et date en lecture seule
        private String _idP;
        [XmlAttribute("idP")]
        public String _IdP{
            get{ return _idP; }
            init{
                if (value == null || value.Length != 2 || !int.TryParse(value, out int id)) {
                    throw new ArgumentException("L'identifiant doit faire 2 chiffres");
                }
                _idP = value;
            }
        }

        [XmlAttribute("statut")] public Statut _Statut{ get; set; }
        [XmlElement("date")] public DateTime _Date { get; init; }
        
        private int _score;
        [XmlElement("score")]
        public int _Score {
            get{ return _score; }
            set{
                if (value < 0) throw new ArgumentException("Le score doit être positif");
                _score = value;
            }
        }

        [XmlElement("duree")] public int _Duree{ get; set; }
        [XmlElement("progression")] public Progression _Progression{ get; set; }
        [XmlElement("resultat")] public List<Resultat> listeResultat{ get; set; }

        public Partie(){
            _idP = String.Empty;
            _Date = DateTime.Now;
            _Progression = new Progression();
            listeResultat = new List<Resultat>();
        }
    }

    public class Progression{
        [XmlElement("epreuveCourante")] public String _EpreuveCourante { get; set; }

        private int _viesRestantes;
        [XmlElement("viesRestantes")]
        public int _ViesRestantes {
            get { return _viesRestantes; }
            set{
                if (value < 0 ||value > 3){
                    throw new ArgumentException("Les vies doivent être entre 0 et 3");
                }
                _viesRestantes = value;
            }
        }

        [XmlElement("offreCollectee")] public List<String> listeOffreCollectee { get; set; }
        [XmlElement("indicesObtenus")] public int _IndicesObtenus { get; set; }
        [XmlElement("codeSecret")] public String _CodeSecret { get; set; }   //pas a peine de verifier si il est null= absent du xml

        public Progression(){
            _EpreuveCourante = "01";
            _viesRestantes = 3;
            listeOffreCollectee = new List<String>();
        }
    }

    public class Resultat{
        [XmlAttribute("epreuve")] public String _Epreuve { get; set; }
        [XmlElement("reussie")] public bool _Reussie { get; set; }
        [XmlElement("viesPerdues")] public int _ViesPerdues { get; set; }
        [XmlElement("erreurs")] public int _Erreurs { get; set; }
        [XmlElement("duree")] public int _Duree { get; set; }

        public Resultat(){
            _Epreuve = String.Empty;
        }
    }
}
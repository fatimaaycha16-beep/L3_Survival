using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace L3_Survival
{
    [XmlRoot("jeu", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/jeu")]
    public class JeuXml
    {
        [XmlAnyElement]
        public XmlElement[] Elements { get; set; }

        private XmlElement Chercher(XmlElement parent, string nom)
        {
            if (parent.LocalName == nom)
                return parent;

            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node is XmlElement element)
                {
                    XmlElement resultat = Chercher(element, nom);

                    if (resultat != null)
                        return resultat;
                }
            }

            return null;
        }

        public string LireValeur(string nom)
        {
            foreach (XmlElement element in Elements)
            {
                XmlElement resultat = Chercher(element, nom);

                if (resultat != null)
                    return resultat.InnerText.Trim();
            }

            return null;
        }

        public XmlElement TrouverCourse()
        {
            foreach (XmlElement element in Elements)
            {
                XmlElement resultat = TrouverCourseDans(element);

                if (resultat != null)
                    return resultat;
            }

            return null;
        }

        private XmlElement TrouverCourseDans(XmlElement element)
        {
            if (element.LocalName == "epreuve")
            {
                string type = element.GetAttribute(
                    "type",
                    "http://www.w3.org/2001/XMLSchema-instance");

                if (type.EndsWith("Course"))
                    return element;
            }

            foreach (XmlNode node in element.ChildNodes)
            {
                if (node is XmlElement enfant)
                {
                    XmlElement resultat = TrouverCourseDans(enfant);

                    if (resultat != null)
                        return resultat;
                }
            }

            return null;
        }

        private int Compter(XmlElement element, string nom)
        {
            int total = element.LocalName == nom ? 1 : 0;

            foreach (XmlNode node in element.ChildNodes)
            {
                if (node is XmlElement enfant)
                    total += Compter(enfant, nom);
            }

            return total;
        }

        public int NombreOffres()
        {
            XmlElement course = TrouverCourse();

            return course == null ? 9 : Compter(course, "offre");
        }

        public int LireDansCourse(string nom, int valeurParDefaut)
        {
            XmlElement course = TrouverCourse();

            if (course == null)
                return valeurParDefaut;

            XmlElement element = Chercher(course, nom);

            if (element != null && int.TryParse(element.InnerText, out int valeur))
                return valeur;

            return valeurParDefaut;
        }

        public static JeuXml Charger(string chemin)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(JeuXml));

            using FileStream fichier = File.OpenRead(chemin);

            return (JeuXml)serializer.Deserialize(fichier);
        }
    }
}
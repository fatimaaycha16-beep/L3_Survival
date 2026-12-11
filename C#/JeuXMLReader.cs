using System;
using System.Collections.Generic;
using System.Xml;

namespace L3_Survival;

public static class JeuXMLReader {
    //lit le fichier xml de façon séquentielle avec xmlReader et affiche sa structure
    //methode faite dans cabinet adaptee avec jeu 
    static public void AnalyseGlobale(string filename) {
        XmlReader reader = XmlReader.Create(filename);
        Console.WriteLine("Entrée dans le document");
        while (reader.Read()) {
            switch (reader.NodeType) {
                case XmlNodeType.XmlDeclaration:
                    Console.WriteLine("Déclaration XML trouvée");
                    break;
                case XmlNodeType.Comment:
                    Console.WriteLine("Commentaire = <{0}>", reader.Value);
                    break;
                case XmlNodeType.Element:
                    Console.WriteLine("-> on entre dans l'élément {0} ({1} attributs)", reader.Name, reader.AttributeCount);
                    for (int i = 0; i < reader.AttributeCount; i++) {
                        reader.MoveToAttribute(i);
                        Console.WriteLine("     -> un attribut {0} trouvé, de valeur {1}", reader.Name, reader.Value);
                    }
                    reader.MoveToElement();
                    if (reader.IsEmptyElement)
                        Console.WriteLine("<- on sort de l'élément {0}", reader.Name);
                    break;
                case XmlNodeType.Text:
                    Console.WriteLine("     du texte : {0}", reader.Value);
                    break;
                case XmlNodeType.EndElement:
                    Console.WriteLine("<- on sort de l'élément {0}", reader.Name);
                    break;
            }
        }
        Console.WriteLine("Sortie du document");
    }

    //recupere le texte de toutes les balises qui sappelent nombalise(fonction prise de cabinet et adaptée)
    static public List<string> GetTextes(string filename, string nomBalise) {
        XmlReader reader = XmlReader.Create(filename);
        List<string> textes = new List<string>();
        while (reader.Read()) {
            switch (reader.NodeType) {
                case XmlNodeType.Element:
                    if (reader.IsStartElement(nomBalise)) {
                        reader.Read(); //on passe sur le texte qui est dans la balise
                        textes.Add(reader.Value);
                    }
                    break;
            }
        }
        return textes;
    }

    //retourne les identifiants des offres, le hashSet évite les doublons d'idO(meme principe de getidpassager)
    static public HashSet<String> GetIdOffres(String filename) {
        XmlReader reader = XmlReader.Create(filename);
        HashSet<String> ids = new HashSet<String>();

        while (reader.Read()) {
            switch (reader.NodeType) {
                case XmlNodeType.Element:
                    if (reader.Name == "jeu")
                        Console.WriteLine("Jeu");

                    if (reader.IsStartElement("offre")) {
                        reader.MoveToFirstAttribute(); // le premier attribut de offre est idO
                        Console.WriteLine("  -> un attribut {0} trouvé, de valeur {1}", reader.Name, reader.Value);
                        ids.Add(reader.Value);
                    }
                    break;

                case XmlNodeType.EndElement:
                    if (reader.Name == "jeu")
                        Console.WriteLine("c'est fini !");
                    break;
            } // end switch
        } // end while
        return ids;
    } // end function
}
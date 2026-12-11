using System;
using System.Collections.Generic;
using System.Xml;

namespace L3_Survival;

/// <summary>
///manipule le fichier joueurXml via DOM et xpath (ajout d'une partie en respectant le xsd)
/// </summary>
public class JoueurDOM {

    private XmlDocument doc;
    private XmlNode root;
    private XmlNamespaceManager nsmgr;

    public JoueurDOM(String filename) {
        doc = new XmlDocument();
        doc.Load(filename);
        // get the root
        root = doc.DocumentElement;
        // nsmgr
        nsmgr = new XmlNamespaceManager(doc.NameTable);
        nsmgr.AddNamespace(root.Prefix, root.NamespaceURI);
    }

    public String GetNSPrefix() {
        return root.Prefix;
    }

    public String GetNSURI() {
        return root.NamespaceURI;
    }
    
    public uint GetNbParties() {
        XmlElement rootElt = (XmlElement) root;
        XmlNodeList partiesNL = rootElt.GetElementsByTagName("partie");
        return (uint)partiesNL.Count;
    }

    //statuts des parties differents(enCours,terminee etc)
    public HashSet<String> GetStatuts() {
        HashSet<String> statuts = new HashSet<string>();
        XmlElement rootElt = (XmlElement) root;
        XmlNodeList partiesNL = rootElt.GetElementsByTagName("partie");
        foreach (XmlNode partie in partiesNL) {
            XmlElement partieElt = (XmlElement)partie;
            String statut = partieElt.GetAttribute("statut");
            statuts.Add(statut);
        }
        return statuts;
    }

    public XmlNodeList GetXPath(String expression, String nsPrefix, String nsURI) {
        nsmgr.AddNamespace(nsPrefix, nsURI);
        return root.SelectNodes(expression, nsmgr);
    }

    //le xsd impose un idP unique sur 2 chiffres,le nouvel identifiant est le+ grand idP connu+1
    private String ProchainIdP() {
        int max = 0;
        foreach (XmlNode idp in GetXPath("//jr:partie/@idP", "jr", root.NamespaceURI)) {
            int id = int.Parse(idp.Value);
            if (id > max)
            {
                max = id;
            }
        }
        return (max + 1).ToString("00");
    }

    //fonction pour factoriser le code de makepartie,crée <nom>texte</nom> dans le namespace du document
    private XmlElement MakeElement(String nom, string texte) {
        XmlElement elt = doc.CreateElement(root.Prefix, nom, root.NamespaceURI);
        elt.InnerText = texte;
        return elt;
    }

    //crée une partie, ses attributs et ses enfants,les donnees en bas sont ajoutés dans l'ordre de sequence du xsd(avec appendChild)
    private XmlElement MakePartie(int score, int duree, String epreuve, int vies) {
        XmlElement partieElt = doc.CreateElement(root.Prefix, "partie", root.NamespaceURI);
        partieElt.SetAttribute("idP", ProchainIdP());
        partieElt.SetAttribute("statut", "terminee");
        partieElt.AppendChild(MakeElement("date", DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss")));
        partieElt.AppendChild(MakeElement("score", score.ToString()));
        partieElt.AppendChild(MakeElement("duree", duree.ToString()));

        XmlElement progression = doc.CreateElement(root.Prefix, "progression", root.NamespaceURI);
        progression.AppendChild(MakeElement("epreuveCourante", epreuve));
        progression.AppendChild(MakeElement("viesRestantes", vies.ToString()));
        progression.AppendChild(MakeElement("indicesObtenus", "0"));
        partieElt.AppendChild(progression);
        return partieElt;
    }

    //on cherche la balise 'parties' et on y ajoute la nouvelle partie
    public void AddPartie(String location, int score, int duree, String epreuve, int vies) {
        var partie = MakePartie(score, duree, epreuve, vies);
        XmlElement rootElt = (XmlElement) root;
        //pas mis le root.prefix avec location psq l'xml nas pas de prefix
        var jrlocation = rootElt.GetElementsByTagName(location).Item(0);
        jrlocation?.AppendChild(partie);
    }
    
    // ajout de save pour sauvegarder la modif dans un fichier pas seulement dans la memoire
    public void Save(String filename) {
        doc.Save(filename);
    }
}
using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;

namespace L3_Survival;
class Program
{ 
    static async Task Main(string[] args)
    {
        try
        {
            if (args.Length > 0 && args[0] == "test")
            {
                await LancerTestsXml();
                return;
            }
            using var game = new Game1();
            game.Run();
        }
        catch (Exception ex)
        {
            File.WriteAllText("erreur.txt", ex.ToString());
        }
    }
    //pour metre les fichier vers la racine du projet 
    static string ObtenirDossierProjet()
    {
        string dir = AppContext.BaseDirectory;
        for (int i = 0; i < 4; i++)
        {
            DirectoryInfo parent = Directory.GetParent(dir);
            if (parent == null) break;
            dir = parent.FullName;
        }
        return dir;
    }
    static async Task LancerTestsXml()
    {
        //pour recuperer la racine du projet 
        string dossierProjet = ObtenirDossierProjet();
        // cest pour lire les fichier dentree xml et xsd
        string jeuXml = Path.Combine(dossierProjet, "XML", "jeu.xml");
        string jeuXsd = Path.Combine(dossierProjet, "XSD", "jeu.xsd");
        string joueurXml = Path.Combine(dossierProjet, "XML", "joueur.xml");
        string joueurXsd = Path.Combine(dossierProjet, "XSD", "joueur.xsd");
        //on stock dans les fichier que on acree dans la racine 
        string dossierResultats = Path.Combine(dossierProjet, "Resultats_Tests");
        string dossierHtml = Path.Combine(dossierProjet, "HTML");

        string nsJeu = "http://www.univ-grenoble-alpes.fr/l3miage/jeu";
        string nsJoueur = "http://www.univ-grenoble-alpes.fr/l3miage/joueur";

        //Validation XSD
        if (File.Exists(jeuXml) && File.Exists(jeuXsd))
            ValiderXml(nsJeu, jeuXsd, jeuXml);

        if (File.Exists(joueurXml) && File.Exists(joueurXsd))
            ValiderXml(nsJoueur, joueurXsd, joueurXml);

        //Sérialisation avec XMLManager mettre les resultat dans le dossier resultat_testes 
        if (File.Exists(jeuXml))
        {
            XMLManager<JeuData> jeuManager = new XMLManager<JeuData>();
            JeuData jeu = jeuManager.Load(jeuXml);
            Console.WriteLine(jeu);
            jeuManager.Save(Path.Combine(dossierResultats, "test_jeu_copie.xml"), jeu);
        }
        if (File.Exists(joueurXml))
        {
            XMLManager<JoueurData> joueurManager = new XMLManager<JoueurData>();
            JoueurData joueur = joueurManager.Load(joueurXml);
            joueurManager.Save(Path.Combine(dossierResultats, "test_joueur_copie.xml"), joueur);
        }
        //lecture avec XmlReader parcous pour afficher les ido
        if (File.Exists(jeuXml))
        {
            using XmlReader reader = XmlReader.Create(jeuXml);
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "offre")
                {
                    string idO = reader.GetAttribute("idO");
                    if (!string.IsNullOrEmpty(idO))
                        Console.WriteLine("Offre idO : " + idO);
                }
            }
        }
        //dom + XPath chrger joueur.xml et afficher les scores trouver apartir de xpath
        if (File.Exists(joueurXml))
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(joueurXml);

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("jr", nsJoueur);

            XmlNodeList scores = doc.SelectNodes("//jr:score", nsmgr);
            if (scores != null)
            {
                foreach (XmlNode n in scores)
                    Console.WriteLine("Score : " + n.InnerText);
            }
        }
        //Transformations xslt
        string xslJoueur = Path.Combine(dossierProjet, "XSLT", "joueur.xsl");
        string xslHistorique = Path.Combine(dossierProjet, "XSLT", "historique.xsl");
        string xslHiscores = Path.Combine(dossierProjet, "XSLT", "hiscores.xsl");
        //placer les fichier html dans leur dossier et les xml dans celui de resultat_test
        string htmlJoueur = Path.Combine(dossierHtml, "joueur.html");
        string xmlHistorique = Path.Combine(dossierResultats, "historique.xml");
        string htmlHiscores = Path.Combine(dossierHtml, "hiscores.html");

        if (File.Exists(joueurXml) && File.Exists(xslJoueur))
            TransformerXslt(joueurXml, xslJoueur, htmlJoueur);

        if (File.Exists(joueurXml) && File.Exists(xslHistorique))
            TransformerXslt(joueurXml, xslHistorique, xmlHistorique);

        if (File.Exists(xmlHistorique) && File.Exists(xslHiscores))
            TransformerXslt(xmlHistorique, xslHiscores, htmlHiscores);

        Console.WriteLine("Tests XML terminés.");
        await Task.CompletedTask;
    }
    static void ValiderXml(string ns, string cheminXsd, string cheminXml)
    {
        XmlReaderSettings settings = new XmlReaderSettings();
        settings.Schemas.Add(ns, cheminXsd);
        settings.ValidationType = ValidationType.Schema;
        settings.ValidationEventHandler += (_, args) =>
        {
            throw new InvalidDataException("Erreur XSD (" + cheminXml + ") : " + args.Message);
        };
        using XmlReader reader = XmlReader.Create(cheminXml, settings);
        while (reader.Read()) { }
    }
    static void TransformerXslt(string entree, string xsl, string sortie)
    {
        XslCompiledTransform transform = new XslCompiledTransform();
        transform.Load(xsl);
        transform.Transform(entree, sortie);
    }
}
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
    static async Task LancerTestsXml()
    {
        string baseDir = AppContext.BaseDirectory;
        string jeuXml = Path.Combine(baseDir, "XML", "jeu.xml");
        string jeuXsd = Path.Combine(baseDir, "XSD", "jeu.xsd");
        string joueurXml = Path.Combine(baseDir, "XML", "joueur.xml");
        string joueurXsd = Path.Combine(baseDir, "XSD", "joueur.xsd");

        string nsJeu = "http://www.univ-grenoble-alpes.fr/l3miage/jeu";
        string nsJoueur = "http://www.univ-grenoble-alpes.fr/l3miage/joueur";

        //Validation XSD
        if (File.Exists(jeuXml) && File.Exists(jeuXsd))
            ValiderXml(nsJeu, jeuXsd, jeuXml);

        if (File.Exists(joueurXml) && File.Exists(joueurXsd))
            ValiderXml(nsJoueur, joueurXsd, joueurXml);

        //Sérialisation avec XMLManager
        if (File.Exists(jeuXml))
        {
            XMLManager<JeuData> jeuManager = new XMLManager<JeuData>();
            JeuData jeu = jeuManager.Load(jeuXml);
            Console.WriteLine(jeu);
            jeuManager.Save(Path.Combine(baseDir, "XML", "jeu_copie.xml"), jeu);
        }
        if (File.Exists(joueurXml))
        {
            XMLManager<JoueurData> joueurManager = new XMLManager<JoueurData>();
            JoueurData joueur = joueurManager.Load(joueurXml);
            joueurManager.Save(Path.Combine(baseDir, "XML", "joueur_copie.xml"), joueur);
        }
        //lecture avec XmlReader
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
        //dom + XPath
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
        string dossierHtml = Path.Combine(baseDir, "HTML");
        Directory.CreateDirectory(dossierHtml);

        string xslJoueur = Path.Combine(baseDir, "XSLT", "joueur.xsl");
        string xslHistorique = Path.Combine(baseDir, "XSLT", "historique.xsl");
        string xslHiscores = Path.Combine(baseDir, "XSLT", "hiscores.xsl");

        string htmlJoueur = Path.Combine(dossierHtml, "joueur.html");
        string xmlHistorique = Path.Combine(dossierHtml, "historique.xml");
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
using System;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace L3_Survival;

public static class XMLUtils {
    public static async Task ValidateXmlFileAsync(string schemaNamespace, string xsdFilePath, string xmlFilePath) {
        var settings = new XmlReaderSettings();
        settings.Schemas.Add(schemaNamespace, xsdFilePath);
        settings.ValidationType = ValidationType.Schema;
        Console.WriteLine("Nombre de schemas utilisés dans la validation : " + settings.Schemas.Count);
        settings.ValidationEventHandler += ValidationCallBack;
        var readItems = XmlReader.Create(xmlFilePath, settings);
        while (readItems.Read()) { }
        Console.WriteLine("Validation terminée : " + xmlFilePath);//on a ajouter ca pour confirmer si la lecture du fichier xml a ete faite
    }

    private static void ValidationCallBack(object? sender, ValidationEventArgs e) {
        if (e.Severity.Equals(XmlSeverityType.Warning)) {
            Console.Write("WARNING: ");
            Console.WriteLine(e.Message);
        } else if (e.Severity.Equals(XmlSeverityType.Error)) {
            Console.Write("ERROR: ");
            Console.WriteLine(e.Message);
        }
    }

    // transformation xslt 
    public static void XslTransform(string xmlFilePath, string xsltFilePath, string htmlFilePath) {
        XPathDocument xpathDoc = new XPathDocument(xmlFilePath);
        XslCompiledTransform xslt = new XslCompiledTransform();
        xslt.Load(xsltFilePath);
        using (XmlTextWriter htmlWriter = new XmlTextWriter(htmlFilePath, null)) {
            xslt.Transform(xpathDoc, null, htmlWriter);
        }
    }
}
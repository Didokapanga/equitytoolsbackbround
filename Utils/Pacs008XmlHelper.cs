using System.Text.RegularExpressions;
using System.Xml.Serialization;
using EquityToolsBackground.Models;

public static class Pacs008XmlHelper
{
    public static Document ParseAndNormalizeDocument(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            throw new ArgumentException("Le contenu XML est vide ou nul.");

        // 1. Nettoyer les caractères problématiques (& non échappés)
        string cleanedXml = CleanXml(xmlContent);

        // 2. Corriger les IBAN : compléter à 23 caractères si besoin
        string normalizedXml = NormalizeIbanInXml(cleanedXml);

        // 3. Désérialiser le XML en Document
        var document = DeserializeDocumentFromString(normalizedXml);

        return document;
    }

    private static string CleanXml(string xml)
    {
        // Attention : on remplace les & isolés par &amp; (à affiner selon les cas réels)
        string safeXml = Regex.Replace(xml, @"&(?!amp;|lt;|gt;|apos;|quot;)", "&amp;");

        return safeXml;
    }

    private static string NormalizeIbanInXml(string xml)
    {
        // Regex pour trouver les IBAN dans les balises <IBAN>...</IBAN>
        var ibanRegex = new Regex(@"<IBAN>(.*?)<\/IBAN>", RegexOptions.IgnoreCase);

        string result = ibanRegex.Replace(xml, match =>
        {
            string ibanContent = match.Groups[1].Value.Trim();

            if (ibanContent.Length < 23)
            {
                ibanContent = ibanContent.PadLeft(23, '0');
            }

            return $"<IBAN>{ibanContent}</IBAN>";
        });

        return result;
    }

    private static Document DeserializeDocumentFromString(string xml)
    {
        var serializer = new XmlSerializer(typeof(Document));

        using (TextReader reader = new StringReader(xml))
        {
            return (Document)serializer.Deserialize(reader);
        }
    }
}

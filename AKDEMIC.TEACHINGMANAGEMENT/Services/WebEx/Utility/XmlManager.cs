using System.IO;
using System.Xml;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Utility
{
    public class XmlManager
    {
        public static XmlDocument GetXmlDocument(Stream stream)
        {
            //using (stream)
            using (var reader = new StreamReader(stream))
            {
                var streamResult = reader.ReadToEnd();
                var xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(streamResult);
                return xmlDocument;
            }
        }

        public static string GetTagNameContent(XmlDocument document, string tagName)
        {
            var tagNameContent = document.GetElementsByTagName(tagName)[0]?.InnerText;
            return tagNameContent;
        }

        public static bool IsValidXml(XmlDocument document)
        {
            var result = GetTagNameContent(document, "serv:result");
            return result == "SUCCESS" ? true : false;
        }
    }
}

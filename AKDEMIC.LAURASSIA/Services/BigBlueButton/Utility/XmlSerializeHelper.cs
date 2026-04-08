using System.IO;
using System.Xml.Serialization;

namespace AKDEMIC.LAURASSIA.Services.Utility
{
    public static class XmlSerializeHelper
    {
        public static T Deserialize<T>(this string input) where T : class
        {
            var ser = new System.Xml.Serialization.XmlSerializer(typeof(T));

            using (var sr = new StringReader(input))
            {
                return (T)ser.Deserialize(sr);
            }
        }

        public static string Serialize<T>(this T ObjectToSerialize)
        {
            var xmlSerializer = new XmlSerializer(ObjectToSerialize.GetType());

            using (var textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, ObjectToSerialize);
                return textWriter.ToString();
            }
        }
    }
}

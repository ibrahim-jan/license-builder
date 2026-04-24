using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace LicenseBuilder
{
    public static class FHKTLicenseSerializer
    {
        public static string ToXml(FHKTLicense license)
        {
            var serializer = new XmlSerializer(typeof(FHKTLicense));

            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, "FHKT:LYNX:LICENSE");

            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                Indent = true,
                OmitXmlDeclaration = false
            };

            using var stream = new MemoryStream();
            using (var writer = XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, license, ns);
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        public static FHKTLicense FromXml(string xml)
        {
            var serializer = new XmlSerializer(typeof(FHKTLicense));
            using var reader = new StringReader(xml);
            return (FHKTLicense)serializer.Deserialize(reader)!;
        }
    }
}

using System.Xml.Serialization;

namespace LicenseBuilder
{
    [XmlRoot("License", Namespace = "FHKT:LYNX:LICENSE")]
    public class FHKTLicense
    {
        [XmlAttribute("version")]
        public string Version { get; set; } = "1.0";

        public string LicenseId { get; set; }

        public string Product { get; set; }

        public string Customer { get; set; }

        public DateTime IssuedOn { get; set; }

        public DateTime ExpiresOn { get; set; }

        public int NotifyDays { get; set; }

        public int GraceDays { get; set; }
    }
}

using LicenseBuilder;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

if (args.Length == 0)
{
    Console.WriteLine("Enter command (press enter without args to see readme):");
    Console.Write("> ");

    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        ReadMe();
        Console.ReadLine();
    }

    args = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    switch (args[0].ToLowerInvariant())
    {
        case "generate" when args.Length == 3:
            GenerateKeys(args[1], args[2]);
            Console.WriteLine("Private and public keys generated successfully!");
            Console.ReadLine();
            break;

        case "create" when args.Length == 6:
            CreateLicenseFile(
                args[1],                    // product
                args[2],                    // customer
                DateTime.Parse(args[3]),    // expiry              
                int.Parse(args[4]),         // notify days
                int.Parse(args[5])          // grace days
            );
            Console.WriteLine("License file created successfully!");
            Console.ReadLine();
            break;

        case "sign" when args.Length == 3:
            SignLicense(args[1], args[2]);
            Console.WriteLine("License file signed successfully!");
            Console.ReadLine();
            break;

        case "verify" when args.Length == 3:
            var isValid = VerifyLicense(args[1], args[2]);
            if (isValid)
                Console.WriteLine("License file verified successfully!");
            else
                Console.WriteLine("License file is not valid!");
            Console.ReadLine();
            break;

        default:
            ReadMe();
            Console.ReadLine();
            break;
    }
}

static void ReadMe()
{
    Console.WriteLine("**************************************************************");
    Console.WriteLine("");
    Console.WriteLine("License Generation Utility");
    Console.WriteLine("");
    Console.WriteLine("To create a public/private key pair:");
    Console.WriteLine("    c:\\> LicenseBuilder generate public.key private.key");
    Console.WriteLine("");
    Console.WriteLine("To create a licence file:");
    Console.WriteLine("    c:\\> LicenseBuilder create [appName] [customerName] [expiryDate] [notifyDays] [graceDays]");
    Console.WriteLine("");
    Console.WriteLine("To sign a license:");
    Console.WriteLine("    c:\\> LicenseBuilder sign license.txt private.key");
    Console.WriteLine("");
    Console.WriteLine("To verify license:");
    Console.WriteLine("    c:\\> LicenseBuilder verify license.txt public.key");
    Console.WriteLine("");
    Console.WriteLine("**************************************************************");
}

static void GenerateKeys(string publicKeyFile, string privateKeyFile)
{
    RSA rsa = RSA.Create(3072);

    File.WriteAllText(privateKeyFile, Convert.ToBase64String(rsa.ExportRSAPrivateKey()));
    File.WriteAllText(publicKeyFile, Convert.ToBase64String(rsa.ExportRSAPublicKey()));
}

static void CreateLicenseFile(string product, string customer, DateTime expiresOn, int notifyDays, int graceDays)
{
    var license = new FHKTLicense
    {
        LicenseId = Guid.NewGuid().ToString(),
        Product = product,
        Customer = customer,
        IssuedOn = DateTime.UtcNow,
        ExpiresOn = expiresOn,      
        NotifyDays = notifyDays,
        GraceDays = graceDays
    };

    var xml = FHKTLicenseSerializer.ToXml(license);

    File.WriteAllText("license.txt", xml);
}

static void SignLicense(string xmlPath, string privateKeyPath)
{
    var doc = new XmlDocument { PreserveWhitespace = true };
    doc.Load(xmlPath);

    var rsa = RSA.Create();

    rsa.ImportRSAPrivateKey(Convert.FromBase64String(File.ReadAllText(privateKeyPath)), out _);

    var signedXml = new SignedXml(doc)
    {
        SigningKey = rsa
    };

    signedXml.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;

    var reference = new Reference("");
    reference.DigestMethod = SignedXml.XmlDsigSHA256Url;
    reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());

    signedXml.AddReference(reference);
    signedXml.ComputeSignature();

    doc.DocumentElement!.AppendChild(doc.ImportNode(signedXml.GetXml(), true));

    doc.Save(xmlPath);
}

static bool VerifyLicense(string xmlPath, string publicKeyPath)
{
    var doc = new XmlDocument { PreserveWhitespace = true };
    doc.Load(xmlPath);

    var rsa = RSA.Create();
    rsa.ImportRSAPublicKey(Convert.FromBase64String(File.ReadAllText(publicKeyPath)), out _);

    var signedXml = new SignedXml(doc);
    var signatureNode = doc.GetElementsByTagName("Signature")[0] as XmlElement;

    if (signatureNode == null)
        return false;

    signedXml.LoadXml(signatureNode);
    var isValid = signedXml.CheckSignature(rsa);

    return isValid;
}
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace testFirmaDigital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Firma XML con certificado DNIe (.xsig) ===");

            try
            {
                string inputPath = SolicitarRutaXml();
                X509Certificate2 certificate = SeleccionarCertificado();
                MostrarValidezCertificado(certificate);
                string outputPath = FirmarXml(inputPath, certificate);

                Console.WriteLine();
                Console.WriteLine("Documento firmado correctamente:");
                Console.WriteLine(outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }

        private static void MostrarValidezCertificado(X509Certificate2 certificado)
        {
            Console.WriteLine();
            Console.WriteLine("El certificado es válido hasta el {0:yyyy-MM-dd HH:mm:ss}", certificado.NotAfter);
        }

        private static string SolicitarRutaXml()
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write("Ruta del fichero XML a firmar: ");
                string inputPath = (Console.ReadLine() ?? string.Empty).Trim('"', ' ');

                if (!File.Exists(inputPath))
                {
                    Console.WriteLine("El fichero no existe. Inténtalo de nuevo.");
                    continue;
                }

                if (!string.Equals(Path.GetExtension(inputPath), ".xml", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("El fichero debe tener extensión .xml.");
                    continue;
                }

                return inputPath;
            }
        }

        private static X509Certificate2 SeleccionarCertificado()
        {
            string thumbprintConfigurado = ObtenerThumbprintConfigurado();
            string thumbprintBuscado = NormalizarThumbprint(thumbprintConfigurado);

            using (X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                foreach (X509Certificate2 cert in store.Certificates)
                {
                    if (NormalizarThumbprint(cert.Thumbprint) == thumbprintBuscado)
                    {
                        if (!cert.HasPrivateKey)
                        {
                            throw new InvalidOperationException("El certificado configurado no tiene clave privada.");
                        }

                        if (cert.NotBefore > DateTime.Now || cert.NotAfter < DateTime.Now)
                        {
                            throw new InvalidOperationException("El certificado configurado no está vigente en este momento.");
                        }

                        return cert;
                    }
                }
            }

            throw new InvalidOperationException("No se encontró el certificado configurado en el almacén de usuario. Revisa la clave SigningCertificateThumbprint en App.config.");
        }

        private static string ObtenerThumbprintConfigurado()
        {
            XmlDocument configDoc = new XmlDocument();
            configDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            XmlNode node = configDoc.SelectSingleNode("/configuration/appSettings/add[@key='SigningCertificateThumbprint']");
            string thumbprint = node == null ? null : node.Attributes["value"]?.Value;

            if (string.IsNullOrWhiteSpace(thumbprint))
            {
                throw new InvalidOperationException("Falta configurar SigningCertificateThumbprint en App.config.");
            }

            return thumbprint;
        }

        private static string NormalizarThumbprint(string thumbprint)
        {
            return (thumbprint ?? string.Empty).Replace(" ", string.Empty).ToUpperInvariant();
        }

        private static string FirmarXml(string inputPath, X509Certificate2 cert)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.PreserveWhitespace = true;
            xmlDoc.Load(inputPath);

            SignedXml signedXml = new SignedXml(xmlDoc);
            RSA rsaKey = cert.GetRSAPrivateKey();
            if (rsaKey == null)
            {
                throw new InvalidOperationException("El certificado seleccionado no tiene clave privada RSA disponible.");
            }

            signedXml.SigningKey = rsaKey;
            signedXml.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA256Url;

            Reference reference = new Reference(string.Empty);
            reference.DigestMethod = SignedXml.XmlDsigSHA256Url;
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            reference.AddTransform(new XmlDsigC14NTransform());
            signedXml.AddReference(reference);

            KeyInfo keyInfo = new KeyInfo();
            keyInfo.AddClause(new KeyInfoX509Data(cert));
            signedXml.KeyInfo = keyInfo;

            signedXml.ComputeSignature();

            XmlElement signatureElement = signedXml.GetXml();
            xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(signatureElement, true));

            string outputPath = Path.ChangeExtension(inputPath, ".xsig");
            xmlDoc.Save(outputPath);
            return outputPath;
        }
    }
}

using System.Security.Cryptography;
using System.Text;

namespace KeyGeneratorRSA.Services
{
    public class RsaKeyGeneratorService
    {
        public void GenerateBase64Keys()
        {
            Console.WriteLine("Generando clave RSA 3072...\n");

            using var rsa = RSA.Create(3072);

            var privateKeyBytes = rsa.ExportPkcs8PrivateKey();
            var privateKeyB64 = Convert.ToBase64String(privateKeyBytes);

            var publicKeyBytes = rsa.ExportSubjectPublicKeyInfo();
            var publicKeyB64 = Convert.ToBase64String(publicKeyBytes);

            var basePath = Directory.GetCurrentDirectory();
            var privatePath = Path.Combine(basePath, "private_key_pkcs8.b64.txt");
            var publicPath = Path.Combine(basePath, "public_key_spki.b64.txt");

            File.WriteAllText(privatePath, privateKeyB64);
            File.WriteAllText(publicPath, publicKeyB64);

            Console.WriteLine("Claves generadas correctamente (Base64):");
            Console.WriteLine($"Private Key (PKCS#8): {privatePath}");
            Console.WriteLine($"Public  Key (SPKI):   {publicPath}");
            Console.WriteLine();

            Console.WriteLine("✅ Pega esto en launchSettings.json (environmentVariables):");
            Console.WriteLine($"\"Crypto__PrivateKeyPem\": \"{privateKeyB64}\"");
            Console.WriteLine();

            Console.WriteLine("✅ Recomendado también agregar un KeyId:");
            Console.WriteLine("\"Crypto__KeyId\": \"rsa-2026-01\"");
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("⚠ NO subas private_key.pem al repositorio.");
            Console.WriteLine();

            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        public void GenerateMoviiPaymentPageKeys()
        {
            Console.WriteLine("Generando par de llaves RSA 2048 para Movii Payment Page...\n");

            using var rsa = RSA.Create(2048);

            var privateKeyPem = ExportPrivateKeyPkcs1Pem(rsa);
            var publicKeyPem = ExportPublicKeyPem(rsa);

            var basePath = Directory.GetCurrentDirectory();

            var privatePath = Path.Combine(basePath, "merchant_private_key.pem");
            var publicPath = Path.Combine(basePath, "merchant_public_key.pem");

            File.WriteAllText(privatePath, privateKeyPem, Encoding.ASCII);
            File.WriteAllText(publicPath, publicKeyPem, Encoding.ASCII);

            Console.WriteLine("Claves generadas correctamente:");
            Console.WriteLine($"Private Key: {privatePath}");
            Console.WriteLine($"Public Key:  {publicPath}");
            Console.WriteLine();

            Console.WriteLine("LLAVE PÚBLICA Movii / GLIC:");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(publicKeyPem);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();

            Console.WriteLine("LLAVE PRIVADA PARA USAR EN TU SISTEMA:");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(privateKeyPem);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();

            Console.WriteLine("IMPORTANTE:");
            Console.WriteLine("- Usa merchant_private_key.pem para generar el signature.");
        }

        private static string ExportPrivateKeyPkcs1Pem(RSA rsa)
        {
            var privateKeyBytes = rsa.ExportRSAPrivateKey();

            return BuildPem(
                "RSA PRIVATE KEY",
                privateKeyBytes
            );
        }

        private static string ExportPublicKeyPem(RSA rsa)
        {
            var publicKeyBytes = rsa.ExportSubjectPublicKeyInfo();

            return BuildPem(
                "PUBLIC KEY",
                publicKeyBytes
            );
        }

        private static string BuildPem(string label, byte[] data)
        {
            var base64 = Convert.ToBase64String(data);

            var builder = new StringBuilder();
            builder.AppendLine($"-----BEGIN {label}-----");

            for (var i = 0; i < base64.Length; i += 64)
            {
                var length = Math.Min(64, base64.Length - i);
                builder.AppendLine(base64.Substring(i, length));
            }

            builder.AppendLine($"-----END {label}-----");

            return builder.ToString();
        }
    }
}

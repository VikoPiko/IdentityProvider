using K2.Cryptography.Extensions;
using System.Security.Cryptography;
using System.Text;

namespace K2.Cryptography.Oidc.Jwks
{
    public sealed class SigningKeyProvider
    {
        private readonly RSA _rsa = RSA.Create(2048);

        public string KeyId { get; }

        public SigningKeyProvider()
        {
            KeyId = ComputeThumbprint(_rsa);
        }

        private static string ComputeThumbprint(RSA rsa)
        {
            var p = rsa.ExportParameters(false);

            // RFC 7638: lexicographic order, no whitespace
            var json = $$$"""{"e":"{{{Base64UrlEncoder.Encode(p.Exponent!)}}}","kty":"RSA","n":"{{{Base64UrlEncoder.Encode(p.Modulus!)}}}"}""";

            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
            return Base64UrlEncoder.Encode(hash);
        }

        public RSA GetPrivateKey()
        {
            return _rsa;
        }

        public RSAParameters GetPublicParameters()
        {
            return _rsa.ExportParameters(includePrivateParameters: false);
        }
    }
}

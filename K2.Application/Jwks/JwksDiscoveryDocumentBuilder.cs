using K2.Cryptography.Extensions;
using K2.Cryptography.Oidc.Jwks;

namespace K2.Application.Jwks
{
    public sealed class JwksDiscoveryDocumentBuilder
    {
        private readonly SigningKeyProvider _signingKeyProvider;
        public JwksDiscoveryDocumentBuilder(SigningKeyProvider signingKeyProvider)
        {
            _signingKeyProvider = signingKeyProvider;
        }

        public JwksDiscoveryDocument Build()
        {
            var publicParameters = _signingKeyProvider.GetPublicParameters();

            return new JwksDiscoveryDocument
            {
                Keys = [
                    new JwksKey
                    {
                        KeyType = "RSA",
                        Use = "sig",
                        KeyId = _signingKeyProvider.KeyId,
                        Algorithm = "RS256",
                        Modulus = Base64UrlEncoder.Encode(publicParameters.Modulus!),
                        Exponent = Base64UrlEncoder.Encode(publicParameters.Exponent!)
                    }
                ]
            };
        }
    }
}

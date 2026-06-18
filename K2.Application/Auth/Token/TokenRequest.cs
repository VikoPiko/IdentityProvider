namespace IdentityProvider.Application.Auth.Token
{
    public sealed record TokenRequest(
    string grant_type,
    string code,
    string redirect_uri,
    string client_id);
}

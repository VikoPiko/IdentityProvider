namespace IdentityProvider.Application.Auth.Login
{
    public sealed record LoginCommand(
        string Email,
        string Password);
}

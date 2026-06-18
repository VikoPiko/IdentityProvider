namespace IdentityProvider.Application.Auth.Register
{
    public sealed record RegisterCommand(
        string Email,
        string Password,
        string? DisplayName);
}

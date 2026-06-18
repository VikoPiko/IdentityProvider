namespace K2.Application.Auth.Register
{
    public sealed record RegisterCommand(
        string Email,
        string Password,
        string? DisplayName);
}

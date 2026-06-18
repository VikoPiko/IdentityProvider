namespace K2.Application.Auth.Login
{
    public sealed record LoginCommand(
        string Email,
        string Password);
}

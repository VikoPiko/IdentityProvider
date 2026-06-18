namespace K2.Application.Auth.Login
{
    public sealed record LoginResult(
        Guid? Id,
        string Email,
        string? DisplayName);
}

using IdentityProvider.Domain.Entities.User;

namespace IdentityProvider.Application.Auth.Login
{
    public sealed record LoginResult(
        Guid? Id,
        string Email,
        string? DisplayName);
}

namespace IdentityProvider.Application.Auth.Register
{
    public sealed class RegisterResult
    {
        public RegisterResult(Guid userId,
            string email,
            string displayName
            )
        {
            UserId = userId;
            Email = email;
            DisplayName = displayName;
        }

        public Guid? UserId { get; }
        public string Email { get; }
        public string DisplayName { get; }
    }
}

using K2.Domain.Exceptions;

namespace K2.Domain.Entities.User
{
    public sealed class User : Entity<Guid>
    {
        private User()
        {
        }
        private User(Guid id, string email, string passwordHash, string? displayName)
        {
            Id = id;
            Email = email;
            PasswordHash = passwordHash;
            DisplayName = displayName;
        }

        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? DisplayName { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsEmailConfirmed { get; set; } = true;

        public static User Create(string email, string passwordHash, string? displayName)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email cannot be empty.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new DomainException("Password hash cannot be empty.");

            return new User(Guid.NewGuid(), email, passwordHash, displayName);
        }
    }
}

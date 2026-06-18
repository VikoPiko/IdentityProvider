namespace K2.Application.Abstractions
{
    /// <summary>
    /// Interface <i>IPasswordHasher</i> is responsible for modeling the contract for a PasswordHasher implementation.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Method <i>HashPassword</i> creates a hash of the incoming string and returns a <value>string</value>.
        /// </summary>
        /// <param name="password">Incoming raw password string</param>
        string HashPassword(string password);

        /// <summary>
        /// Method <c>VerifyPasswordMatch</c> returns a <value>bool</value> based on whether Password and PasswordHash match.
        /// Usual implementation would first hash the incoming password, then compare to the password hash.
        /// </summary>
        /// <param name="password">the incoming raw password string</param>
        /// <param name="passwordHash">a password hash used for comparison with raw password</param>
        bool VerifyPasswordMatch(string password, string passwordHash);
    }
}

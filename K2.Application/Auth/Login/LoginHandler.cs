using K2.Application.Abstractions;
using K2.Application.Abstractions.Repositories;
using K2.Domain.Extensions;

namespace IdentityProvider.Application.Auth.Login
{
    public sealed class LoginHandler(
        IPasswordHasher passwordHasher,
        IUserRepository userRepository)
    {
        public async Task<Result<LoginResult>> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(command.Email))
                return Result<LoginResult>.Failure("Email is required.");

            if (string.IsNullOrWhiteSpace(command.Password))
                return Result<LoginResult>.Failure("Password is required.");

            var existingUser = await userRepository.FindUserByEmail(
                command.Email,
                cancellationToken);

            if (existingUser is null)
                return Result<LoginResult>.Failure("Invalid credentials.");

            var passwordsMatch = passwordHasher.VerifyPasswordMatch(
                command.Password,
                existingUser.PasswordHash);

            if (!passwordsMatch)
                return Result<LoginResult>.Failure("Invalid credentials.");

            var result = new LoginResult(
                existingUser.Id,
                existingUser.Email,
                existingUser.DisplayName);

            return Result<LoginResult>.Success(result);
        }
    }
}

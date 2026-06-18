using K2.Application.Abstractions;
using K2.Application.Abstractions.Repositories;
using K2.Domain.Entities.User;
using K2.Domain.Extensions;

namespace IdentityProvider.Application.Auth.Register
{
    public sealed class RegisterHandler(
        IUserRepository _userRepository,
        IPasswordHasher _passwordHasher
        )
    {
        public async Task<Result<RegisterResult>> HandleAsync(RegisterCommand command, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(command.Email))
                return Result<RegisterResult>.Failure("Email is required.");

            if (string.IsNullOrWhiteSpace(command.Password))
                return Result<RegisterResult>.Failure("Password is required.");

            var existingUser = await _userRepository.FindUserByEmail(command.Email, cancellationToken);

            if (existingUser is not null)
                return Result<RegisterResult>.Failure("Email is already registered");

            var passwordHash = _passwordHasher.HashPassword(command.Password);

            var user = User.Create(
                command.Email,
                passwordHash,
                command.DisplayName);

            await _userRepository.CreateUser(user, cancellationToken);

            var result = new RegisterResult(
                user.Id,
                user.Email,
                user.DisplayName ?? user.Email);

            return Result<RegisterResult>.Success(result);
        }
    }
}

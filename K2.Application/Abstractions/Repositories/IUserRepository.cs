using K2.Domain.Entities.User;

namespace K2.Application.Abstractions.Repositories
{
    public interface IUserRepository
    {
        Task<User?> FindUserById(Guid id, CancellationToken cancellationToken);
        Task<User?> FindUserByEmail(string email, CancellationToken cancellationToken);

        Task<User?> CreateUser(User user, CancellationToken cancellationToken);
        Task<List<User>> GetAllUsersAsync();
    }
}

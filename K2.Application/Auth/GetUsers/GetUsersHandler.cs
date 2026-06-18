using K2.Application.Abstractions.Repositories;
using K2.Domain.Entities.User;

namespace IdentityProvider.Application.Auth.GetUsers
{
    public class GetUsersHandler(
        IUserRepository userRepository)
    {
        public async Task<List<User>> HandleAsync(CancellationToken cancellationToken)
        {
            return await userRepository.GetAllUsersAsync();
        }
    }
}

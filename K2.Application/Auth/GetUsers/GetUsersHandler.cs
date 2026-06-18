using K2.Application.Abstractions.Repositories;
using K2.Domain.Entities.User;

namespace K2.Application.Auth.GetUsers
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

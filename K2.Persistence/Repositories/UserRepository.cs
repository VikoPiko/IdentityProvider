using IdentityProvider.Persistence.DatabaseContext;
using K2.Application.Abstractions.Repositories;
using K2.Domain.Entities.User;
using K2.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace IdentityProvider.Persistence.Repositories
{
    public sealed class UserRepository(
        IdentityDbContext _context,
        IUnitOfWork _unitOfWork) : IUserRepository
    {
        public async Task<User> CreateUser(User user, CancellationToken cancellationToken)
        {
            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == user.Email, cancellationToken);

            if (existingUser is not null)
                throw new DomainException("User already exists.");

            user.Id = Guid.NewGuid();

            await _context.Users.AddAsync(user);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task<User?> FindUserByEmail(string email, CancellationToken cancellationToken)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<User?> FindUserById(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Users.FindAsync([id], cancellationToken);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}

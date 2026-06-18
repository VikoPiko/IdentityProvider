using IdentityProvider.Application.Abstractions.Repositories;
using IdentityProvider.Persistence.DatabaseContext;

namespace IdentityProvider.Persistence
{
    public sealed class UnitOfWork(
        IdentityDbContext _context) : IUnitOfWork
    {
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

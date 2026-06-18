using K2.Application.Abstractions.Repositories;
using K2.Persistence.DatabaseContext;

namespace K2.Persistence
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

using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;

public class SyncVersionAllocator
{
    private readonly KhataDbContext _dbContext;

    public SyncVersionAllocator(KhataDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<long> NextAsync(CancellationToken cancellationToken)
    {
        var counter = await _dbContext.SyncCounters
            .SingleAsync(x => x.Id == 1, cancellationToken)
            .ConfigureAwait(false);
        counter.Value += 1;
        return counter.Value;
    }
}

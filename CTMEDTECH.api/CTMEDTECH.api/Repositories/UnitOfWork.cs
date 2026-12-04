using CTMEDTECH.api.Data;
using CTMEDTECH.api.Repositories.Interfaces;

namespace CTMEDTECH.api.Repositories;

public class UnitOfWork(
    AppDbContext dbContext,
    IClientRepository clients,
    ILabBatchRepository batches) : IUnitOfWork
{
    public IClientRepository Clients { get; } = clients;
    public ILabBatchRepository Batches { get; } = batches;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await action();
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}

namespace CDMEDTECH.api.Repositories.Interfaces;

public interface IUnitOfWork
{
    IClientRepository Clients { get; }
    ILabBatchRepository Batches { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);
}

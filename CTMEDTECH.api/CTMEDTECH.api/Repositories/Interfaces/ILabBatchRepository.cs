using CTMEDTECH.api.Domain.Entities;

namespace CTMEDTECH.api.Repositories.Interfaces;

public interface ILabBatchRepository
{
    Task AddAsync(ImportBatch batch, CancellationToken cancellationToken = default);

    Task<ImportBatch?> GetLatestBatchAsync(CancellationToken cancellationToken = default);

    Task<LabRecord?> GetLatestRecordByClientCodeAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        bool trackChanges = false,
        CancellationToken cancellationToken = default);
}

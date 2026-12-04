using CDMEDTECH.api.Domain.Entities;

namespace CDMEDTECH.api.Repositories.Interfaces;

public interface ILabBatchRepository
{
    Task AddAsync(ImportBatch batch, CancellationToken cancellationToken = default);

    Task<ImportBatch?> GetLatestBatchAsync(CancellationToken cancellationToken = default);

    Task<LabRecord?> GetLatestRecordByClientCodeAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default);
}

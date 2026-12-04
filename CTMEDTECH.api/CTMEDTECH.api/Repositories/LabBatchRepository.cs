using CTMEDTECH.api.Data;
using CTMEDTECH.api.Domain.Entities;
using CTMEDTECH.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CTMEDTECH.api.Repositories;

public class LabBatchRepository(AppDbContext dbContext) : ILabBatchRepository
{
    public async Task AddAsync(ImportBatch batch, CancellationToken cancellationToken = default)
    {
        await dbContext.ImportBatches.AddAsync(batch, cancellationToken);
    }

    public async Task<ImportBatch?> GetLatestBatchAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.ImportBatches
            .AsNoTracking()
            .OrderByDescending(b => b.ImportedAtUtc)
            .Include(b => b.Records)
                .ThenInclude(r => r.Client)
            .Include(b => b.Records)
                .ThenInclude(r => r.Issues)
            .Include(b => b.Records)
                .ThenInclude(r => r.Measurements)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<LabRecord?> GetLatestRecordByClientCodeAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
    {
        var latestBatchId = await dbContext.ImportBatches
            .AsNoTracking()
            .OrderByDescending(b => b.ImportedAtUtc)
            .Select(b => (Guid?)b.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (latestBatchId is null)
        {
            return null;
        }

        var normalizedCode = clientCode.Trim().ToUpperInvariant();
        IQueryable<LabRecord> query = dbContext.LabRecords;
        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        query = query.Where(r => r.ImportBatchId == latestBatchId.Value &&
                                 r.Client != null &&
                                 r.Client.ClientCode.ToUpper() == normalizedCode);

        if (sampleDate.HasValue)
        {
            query = query.Where(r => r.SampleDate == sampleDate.Value);
        }

        return await query
            .Include(r => r.Client)
            .Include(r => r.Measurements)
            .Include(r => r.Issues)
            .OrderByDescending(r => r.SampleDate)
            .ThenBy(r => r.RowNumber)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

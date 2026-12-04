using CTMEDTECH.api.Data;
using CTMEDTECH.api.Domain.Entities;
using CTMEDTECH.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CTMEDTECH.api.Repositories;

public class ClientRepository(AppDbContext dbContext) : IClientRepository
{
    public async Task<IReadOnlyDictionary<string, Client>> GetByCodesAsync(
        IReadOnlyCollection<string> clientCodes,
        CancellationToken cancellationToken = default)
    {
        if (clientCodes.Count == 0)
        {
            return new Dictionary<string, Client>(StringComparer.OrdinalIgnoreCase);
        }

        var normalized = clientCodes.Select(c => c.ToUpperInvariant()).Distinct().ToList();
        var existing = await dbContext.Clients
            .Where(c => normalized.Contains(c.ClientCode.ToUpper()))
            .ToListAsync(cancellationToken);

        return existing.ToDictionary(c => c.ClientCode, StringComparer.OrdinalIgnoreCase);
    }

    public async Task AddRangeAsync(IEnumerable<Client> clients, CancellationToken cancellationToken = default)
    {
        await dbContext.Clients.AddRangeAsync(clients, cancellationToken);
    }
}

using CTMEDTECH.api.Domain.Entities;

namespace CTMEDTECH.api.Repositories.Interfaces;

public interface IClientRepository
{
    Task<IReadOnlyDictionary<string, Client>> GetByCodesAsync(
        IReadOnlyCollection<string> clientCodes,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<Client> clients, CancellationToken cancellationToken = default);
}

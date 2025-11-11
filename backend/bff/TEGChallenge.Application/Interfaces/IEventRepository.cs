using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Interfaces
{
    public interface IEventRepository
    {
        Task<Event?> GetAsync(long id, CancellationToken ct);
        Task<IReadOnlyList<Event>> GetByVenueAsync(long venueId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct);
        Task<HashSet<long>> GetAllIdsAsync(CancellationToken ct);
        Task UpsertRangeAsync(IEnumerable<Event> events, CancellationToken ct);

        Task<int> SoftDeactivateMissingAsync(long venueId, HashSet<long> newIds, CancellationToken ct);
    }
}

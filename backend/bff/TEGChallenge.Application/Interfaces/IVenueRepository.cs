using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Interfaces
{
    public interface IVenueRepository
    {
        Task<IReadOnlyList<Venue>> GetAllAsync(CancellationToken ct);
        Task<Dictionary<long, Venue>> GetAllByIdAsync(CancellationToken ct);

        Task UpsertRangeAsync(IEnumerable<Venue> venues, CancellationToken ct);
    }
}

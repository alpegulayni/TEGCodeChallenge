using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Interfaces
{
    public interface IExternalEventIngestor
    {
        Task<(IReadOnlyList<Venue> Venues, IReadOnlyList<Event> Events, string? ETagOrNotModified)>
            FetchNormalizeWithEtagAsync(string? lastEtag, CancellationToken ct);
    }
}

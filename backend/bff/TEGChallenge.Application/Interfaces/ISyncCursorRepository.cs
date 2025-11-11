using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Interfaces
{
    public interface ISyncCursorRepository
    {
        Task<SyncCursor> GetAsync(CancellationToken ct);
        Task SaveAsync(SyncCursor cursor, CancellationToken ct);
    }
}

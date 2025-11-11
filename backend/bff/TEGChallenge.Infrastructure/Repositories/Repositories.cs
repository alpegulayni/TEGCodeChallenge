using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TEGChallenge.Application.Interfaces;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Infrastructure.Repositories
{
    public sealed class VenueRepository(AppDbContext db) : IVenueRepository
    {
        public async Task<IReadOnlyList<Venue>> GetAllAsync(CancellationToken ct)
            => await db.Venues.AsNoTracking().OrderBy(v => v.Name).ToListAsync(ct);

        public async Task<Dictionary<long, Venue>> GetAllByIdAsync(CancellationToken ct)
            => await db.Venues.AsNoTracking().ToDictionaryAsync(v => v.Id, ct);

        public async Task UpsertRangeAsync(IEnumerable<Venue> venues, CancellationToken ct)
        {
            foreach (var v in venues)
            {
                var existing = await db.Venues.FindAsync([v.Id], ct);
                if (existing is null) db.Venues.Add(v);
                else existing.UpdateFrom(v.Name, v.Capacity, v.Location);
            }
            await db.SaveChangesAsync(ct);
        }
    }

    public sealed class EventRepository(AppDbContext db) : IEventRepository
    {
        public Task<Event?> GetAsync(long id, CancellationToken ct)
            => db.Events.Include(e => e.Venue).FirstOrDefaultAsync(e => e.Id == id, ct);

        public async Task<IReadOnlyList<Event>> GetByVenueAsync(long venueId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
        {
            var q = db.Events.Include(e => e.Venue).Where(e => e.VenueId == venueId);
            if (from is not null) q = q.Where(e => e.StartDate == null || e.StartDate >= from);
            if (to is not null) q = q.Where(e => e.StartDate == null || e.StartDate < to);
            return await q.OrderBy(e => e.StartDate ?? DateTimeOffset.MaxValue).ToListAsync(ct);
        }

        public async Task<HashSet<long>> GetAllIdsAsync(CancellationToken ct)
            => (await db.Events.AsNoTracking().Select(e => e.Id).ToListAsync(ct)).ToHashSet();

        public async Task UpsertRangeAsync(IEnumerable<Event> events, CancellationToken ct)
        {
            foreach (var ev in events)
            {
                var existing = await db.Events.FindAsync([ev.Id], ct);
                if (existing is null) db.Events.Add(ev);
                else existing.UpdateFrom(ev.Name, ev.StartDate, ev.VenueId, ev.Description);
            }
            await db.SaveChangesAsync(ct);
        }

        public async Task<int> SoftDeactivateMissingAsync(long venueId, HashSet<long> newIds, CancellationToken ct)
        {
            var toDeactivate = await db.Events
                .Where(e => e.VenueId == venueId && !newIds.Contains(e.Id) && e.IsActive)
                .ToListAsync(ct);

            foreach (var e in toDeactivate) e.Deactivate();
            await db.SaveChangesAsync(ct);
            return toDeactivate.Count;
        }
    }

    public sealed class SyncCursorRepository(AppDbContext db) : ISyncCursorRepository
    {
        public async Task<SyncCursor> GetAsync(CancellationToken ct)
            => await db.SyncCursors.FindAsync([1], ct) ?? new SyncCursor();

        public async Task SaveAsync(SyncCursor cursor, CancellationToken ct)
        {
            if (await db.SyncCursors.FindAsync([1], ct) is null) db.SyncCursors.Add(cursor);
            else db.SyncCursors.Update(cursor);
            await db.SaveChangesAsync(ct);
        }
    }

}

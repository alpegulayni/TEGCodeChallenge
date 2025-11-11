using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEGChallenge.Application.DTOs;
using TEGChallenge.Application.Interfaces;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Services
{
    public interface ISyncService
    {
        Task<SyncResultDto> SyncAsync(CancellationToken ct);
    }

    public sealed class SyncService(
        IExternalEventIngestor ingestor,
        IVenueRepository venueRepo,
        IEventRepository eventRepo,
        ISyncCursorRepository cursorRepo) : ISyncService
    {
        private const string SourceUrl = "https://teg-coding-challenge.s3.ap-southeast-2.amazonaws.com/events/event-data.schema.json";

        public async Task<SyncResultDto> SyncAsync(CancellationToken ct)
        {
            var cursor = await cursorRepo.GetAsync(ct);

            IReadOnlyList<Venue> newVenues;
            IReadOnlyList<Event> newEvents;
            string? etagOrStatus;

            (newVenues, newEvents, etagOrStatus) = await ingestor.FetchNormalizeWithEtagAsync(cursor.ETag, ct);

            if (etagOrStatus == "NotModified")
            {
                return new SyncResultDto("not_modified", 0, 0, 0, 0, 0, SourceUrl, DateTimeOffset.UtcNow);
            }

            await venueRepo.UpsertRangeAsync(newVenues, ct);

            var existingIds = await eventRepo.GetAllIdsAsync(ct);
            int inserted = 0, updated = 0, skipped = 0;

            foreach (var ev in newEvents)
            {
                if (ev.VenueId == 0) { skipped++; continue; }
                if (!existingIds.Contains(ev.Id)) inserted++; else updated++;
            }
            await eventRepo.UpsertRangeAsync(newEvents, ct);

            var deactivated = 0;
            foreach (var grp in newEvents.GroupBy(e => e.VenueId))
            {
                deactivated += await eventRepo.SoftDeactivateMissingAsync(grp.Key, grp.Select(e => e.Id).ToHashSet(), ct);
            }

            cursor.ETag = etagOrStatus;
            cursor.LastSuccessfulSync = DateTimeOffset.UtcNow;
            await cursorRepo.SaveAsync(cursor, ct);

            return new SyncResultDto("success", newEvents.Count, inserted, updated, skipped, deactivated, SourceUrl, cursor.LastSuccessfulSync.Value);
        }
    }
}

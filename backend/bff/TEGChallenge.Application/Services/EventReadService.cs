using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using TEGChallenge.Application.DTOs;
using TEGChallenge.Application.Interfaces;

namespace TEGChallenge.Application.Services
{
    public interface IEventReadService
    {
        //TODO: ADD MEMORY CACHING HERE!!!!

        Task<IReadOnlyList<VenueDto>> GetVenues(CancellationToken ct);
        Task<IReadOnlyList<EventDto>> GetEventsByVenue(long venueId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct);
        Task<EventDto?> GetEvent(long id, CancellationToken ct);
    }
    public sealed class EventReadService(IEventRepository events, IVenueRepository venues, IMapper mapper)
        : IEventReadService
    {
        public async Task<IReadOnlyList<VenueDto>> GetVenues(CancellationToken ct)
            => (await venues.GetAllAsync(ct)).Select(mapper.Map<VenueDto>).ToList();

        public async Task<IReadOnlyList<EventDto>> GetEventsByVenue(long venueId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
            => (await events.GetByVenueAsync(venueId, from, to, ct))
                .Where(e => e.IsActive)
                .Select(mapper.Map<EventDto>)
                .OrderBy(e => e.StartDate ?? DateTimeOffset.MaxValue)
                .ToList();

        public async Task<EventDto?> GetEvent(long id, CancellationToken ct)
            => (await events.GetAsync(id, ct)) is { } ev ? mapper.Map<EventDto>(ev) : null;
    }
}

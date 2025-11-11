using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Domain.Entities
{
    public sealed class Event 
    {
        public long Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }
        public DateTimeOffset? StartDate { get; private set; }
        public long VenueId { get; private set; }
        public Venue? Venue { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Event() { }

        public static Event Create(long id, string name, DateTimeOffset? startDate, long venueId, string? description)
            => new()
            {
                Id = id,
                Name = name.Trim(),
                StartDate = startDate,
                VenueId = venueId,
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                IsActive = true
            };

        public void UpdateFrom(string name, DateTimeOffset? startDate, long venueId, string? description)
        {
            Name = name.Trim();
            StartDate = startDate;
            VenueId = venueId;
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            IsActive = true;
        }

        public void Deactivate() => IsActive = false;
    }
}

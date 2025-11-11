using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Application.DTOs
{
    public sealed record EventDto(
     long Id,
     string Name,
     string? Description,
     DateTimeOffset? StartDate,
     long VenueId,
     string VenueName,
     string VenueLocation
 );
}

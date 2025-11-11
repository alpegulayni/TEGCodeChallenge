using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Application.DTOs
{
    public sealed record VenueDto(long Id, string Name, int Capacity, string Location);
}

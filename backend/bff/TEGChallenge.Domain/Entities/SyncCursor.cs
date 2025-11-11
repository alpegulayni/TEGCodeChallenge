using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Domain.Entities
{
    public sealed class SyncCursor
    {
        public int Id { get; set; } = 1;
        public string? ETag { get; set; }
        public DateTimeOffset? LastSuccessfulSync { get; set; }
        public DateTimeOffset? LastAttempt { get; set; }
    }
}

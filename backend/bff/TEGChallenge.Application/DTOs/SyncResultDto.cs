using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEGChallenge.Application.DTOs
{
    public sealed record SyncResultDto(
      string Status,
      int Fetched,
      int Inserted,
      int Updated,
      int Skipped,
      int Deactivated,
      string Source,
      DateTimeOffset LastSynced
  );
}

using Microsoft.AspNetCore.Mvc;
using TEGChallenge.Application.DTOs;
using TEGChallenge.Application.Services;

namespace TEGChallenge.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class EventsController(IEventReadService read, ISyncService sync) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<EventDto>>> ByVenue(
            [FromQuery] long venueId,
            [FromQuery] DateTimeOffset? from,
            [FromQuery] DateTimeOffset? to,
            CancellationToken ct)
        {
            if (venueId <= 0) return BadRequest("venueId is required");
            return Ok(await read.GetEventsByVenue(venueId, from, to, ct));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<EventDto>> GetOne(long id, CancellationToken ct)
            => (await read.GetEvent(id, ct)) is { } dto ? Ok(dto) : NotFound();

        [HttpPost("sync")]
        public async Task<ActionResult<SyncResultDto>> SyncNow(CancellationToken ct)
        {
            try
            {
                var result = await sync.SyncAsync(ct);
                return result.Status == "not_modified"
                    ? StatusCode(StatusCodes.Status304NotModified)
                    : Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    status = "failed",
                    message = "External source unreachable; serving cached data."
                });
            }
        }
    }
}

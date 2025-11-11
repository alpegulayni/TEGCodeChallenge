using Microsoft.AspNetCore.Mvc;
using TEGChallenge.Application.DTOs;
using TEGChallenge.Application.Services;

namespace TEGChallenge.Api.Controllers
{
    [ApiController]
    [Route("api/venues")]
    public sealed class VenuesController(IEventReadService svc) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<VenueDto>>> Get(CancellationToken ct)
            => Ok(await svc.GetVenues(ct));
    }

}

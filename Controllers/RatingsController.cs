using _1DV027_API_Design.Core.Database;
using _1DV027_API_Design.Core.Responses;
using _1DV027_API_Design.Models;
using _1DV027_API_Design.Services;
using Microsoft.AspNetCore.Mvc;
using SQLite;
using System.Net;

namespace _1DV027_API_Design.Controllers
{
    [ApiController]
    [Route("ratings")]
    public class RatingsController : ControllerBase
    {
        private readonly ILogger<RatingsController> logger;
        private readonly IDatabaseConnection databaseConnection;

        public RatingsController(ILogger<RatingsController> logger, IDatabaseConnection databaseConnection)
        {
            this.logger = logger;
            this.databaseConnection = databaseConnection;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int perPage = 10)
        {
            if (page < 0 || perPage < 0)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }

            Ratings[] rawRatings = await databaseConnection.GetEntities<Ratings>(page, perPage);

            // Construct HATEOAS links.
            Dictionary<string, HttpHref> links = new();
            if (page > 1)
            {
                links.Add("back", new HttpHref($"/ratings?page={page - 1}&perPage={perPage}"));
            }

            // There is a *slim* chance that this might add a next link when there are no more entries to fetch. But that chance is very slim...
            if (rawRatings.Length == perPage)
            {
                links.Add("next", new HttpHref($"/ratings?page={page + 1}&perPage={perPage}"));
            }

            return Ok(new RatingResponse
            {
                Ratings = rawRatings.Select(r => r.ToModel()).ToArray(),
                Links = links
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Ratings? rating = await databaseConnection.GetEntityById<Ratings>(id);

                if (rating is null)
                {
                    return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
                }

                return Ok(rating.ToModel());
            }
            catch (SQLiteException)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
        }
    }
}

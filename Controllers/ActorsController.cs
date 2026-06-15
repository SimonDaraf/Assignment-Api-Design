using _1DV027_API_Design.Core.Database;
using _1DV027_API_Design.Core.Responses;
using _1DV027_API_Design.Models;
using _1DV027_API_Design.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _1DV027_API_Design.Controllers
{
    [ApiController]
    [Route("actors")]
    public class ActorsController : ControllerBase
    {
        private readonly ILogger<ActorsController> logger;
        private readonly IDatabaseConnection databaseConnection;

        public ActorsController(ILogger<ActorsController> logger, IDatabaseConnection databaseConnection)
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

            Actors[] rawActors = await databaseConnection.GetEntities<Actors>(page, perPage);

            // Construct HATEOAS links.
            Dictionary<string, HttpHref> links = new();
            if (page > 1)
            {
                links.Add("back", new HttpHref($"/actors?page={page - 1}&perPage={perPage}"));
            }

            // There is a *slim* chance that this might add a next link when there are no more entries to fetch. But that chance is very slim...
            if (rawActors.Length == perPage)
            {
                links.Add("next", new HttpHref($"/actors?page={page + 1}&perPage={perPage}"));
            }

            return Ok(new ActorsResponse
            {
                Actors = rawActors.Select(a => a.ToModel()).ToArray(),
                Links = links
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Actors? actor = await databaseConnection.GetEntityById<Actors>(id);

            return actor is not null ? Ok(actor.ToModel()) : NotFound(HttpStatusCode.NotFound.GetStatusMessage());
        }

        [ProducesResponseType(typeof(Movie[]), (int)HttpStatusCode.OK)]
        [HttpGet("{id}/movies")]
        public async Task<IActionResult> GetMovies(int id)
        {
            Actors? actor = await databaseConnection.GetEntityById<Actors>(id);

            if (actor is null)
            {
                return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
            }

#pragma warning disable CS8619 // We're literally removing any null values, guess the compiler doesn't compile that...
            // First access the join table, and from that access the movies whilst satisfying the nullable criteria.
            Movies[] movies = (await Task.WhenAll((await databaseConnection.GetEntitiesFromIdOf<Actors, ActorMovies>("actor_id", actor))
                .Select(async am => await databaseConnection.GetEntityById<Movies>(am.MovieId))))
                .Where(m => m is not null).ToArray();
#pragma warning restore CS8619

            // Convert to model before returning.
            return Ok(movies.Select(m => m.ToModel()));
        }
    }
}

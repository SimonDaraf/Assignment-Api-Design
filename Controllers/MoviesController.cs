using _1DV027_API_Design.Core.Database;
using _1DV027_API_Design.Core.Responses;
using _1DV027_API_Design.Models;
using _1DV027_API_Design.Models.Requests;
using _1DV027_API_Design.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SQLite;
using System.Net;

namespace _1DV027_API_Design.Controllers
{
    [ApiController]
    [Route("movies")]
    public class MoviesController : ControllerBase
    {
        private readonly ILogger<MoviesController> logger;
        private readonly IDatabaseConnection databaseConnection;
        private readonly IAuthorizationService authorizationService;

        public MoviesController(ILogger<MoviesController> logger, IDatabaseConnection databaseConnection, IAuthorizationService authorizationService)
        {
            this.logger = logger;
            this.databaseConnection = databaseConnection;
            this.authorizationService = authorizationService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int perPage = 10, 
            [FromQuery] string? title = null, [FromQuery] string? genre = null)
        {
            if (page < 0 || perPage < 0)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }

            Movies[] rawMovies = [];

            if (title is not null || genre is not null)
            {
                List<Query> queries = [];
                if (title is not null)
                {
                    queries.Add(new Query("title", title));
                }

                if (genre is not null)
                {
                    queries.Add(new Query("genres", genre));
                }

                rawMovies = await databaseConnection.GetEntities<Movies>(page, perPage, [.. queries]);
            } 
            else 
            {
                // If no query parameters are present or zero, just get the entire list.
                rawMovies = await databaseConnection.GetEntities<Movies>(page, perPage);
            }

            Movie[] movies = rawMovies.Select(movie => movie.ToModel()).ToArray();

            // Construct HATEOAS links.
            Dictionary<string, HttpHref> links = new();
            if (page > 1)
            {
                links.Add("back", new HttpHref($"/movies?page={page - 1}&perPage={perPage}" +
                    $"{(title is not null ? $"&title={title}" : string.Empty)}{(genre is not null ? $"&genre={genre}" : string.Empty)}"));
            }

            // There is a *slim* chance that this might add a next link when there are no more entries to fetch. But that chance is very slim...
            if (movies.Length == perPage)
            {
                links.Add("next", new HttpHref($"/movies?page={page + 1}&perPage={perPage}" +
                    $"{(title is not null ? $"&title={title}" : string.Empty)}{(genre is not null ? $"&genre={genre}" : string.Empty)}"));
            }

            return Ok(new MoviesResponse
            {
                Movies = movies,
                Links = links
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Movies? movie = await databaseConnection.GetEntityById<Movies>(id);

            if (movie is null)
            {
                return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
            }

            return Ok(movie.ToModel());
        }

        [HttpGet("{id}/actors")]
        public async Task<IActionResult> GetActors(int id)
        {
            Movies? movie = await databaseConnection.GetEntityById<Movies>(id);

            if (movie is null)
            {
                return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
            }

            Actors?[] actors = await Task.WhenAll((await databaseConnection.GetEntitiesFromIdOf<Movies, ActorMovies>("movie_id", movie))
                .Select(async am => await databaseConnection.GetEntityById<Actors>(am.ActorId)));

            return Ok(actors.Where(a => a is not null).Select(a => a.ToModel()));
        }

        [HttpGet("{id}/ratings")]
        public async Task<IActionResult> GetReviews(int id)
        {
            Movies? movie = await databaseConnection.GetEntityById<Movies>(id);

            if (movie is null)
            {
                return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
            }

            Rating[] ratings = (await databaseConnection.GetEntitiesFromIdOf<Movies, Ratings>("movie_id", movie))
                .Select(rating => rating.ToModel()).ToArray();

            // Should not be null, but not risking it.
            return Ok(ratings);
        }

        [HttpPost]
        [Consumes("application/json")]
        public async Task<IActionResult> Post([FromBody] MovieRequest request, [FromHeader] string? authorization)
        {
            try
            {
                if (!authorizationService.VerifyJwt(authorization))
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                Movies movie = new Movies
                {
                    Title = request.Title,
                    Description = request.Description,
                    ReleaseDate = new DateTimeOffset(request.ReleaseDate).ToUnixTimeMilliseconds(),
                    Genres = request.Genres is not null ? JsonConvert.SerializeObject(request.Genres) : JsonConvert.SerializeObject(Array.Empty<string>())
                };

                await databaseConnection.Create(movie);

                if (request.Actors is not null)
                {
                    foreach (int actorId in request.Actors)
                    {
                        try
                        {
                            await databaseConnection.Create(new ActorMovies
                            {
                                MovieId = movie.EntityId,
                                ActorId = actorId
                            });
                        }
                        catch (SQLiteException)
                        {
                            continue;
                        }
                    }
                }

                return CreatedAtAction("Post", movie.ToModel());
            }
            catch (Exception e)
            {
                logger.LogError(e, e.Message);
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromHeader] string? authorization)
        {
            try
            {
                if (!authorizationService.VerifyJwt(authorization))
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                Movies? movie = await databaseConnection.GetEntityById<Movies>(id);

                if (movie is null)
                {
                    return NotFound(HttpStatusCode.BadRequest.GetStatusMessage());
                }

                await databaseConnection.Delete(movie);

                return NoContent();
            }
            catch (SQLiteException)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
            catch (Exception)
            {
                return Problem(HttpStatusCode.InternalServerError.GetStatusMessage());
            }
        }

        [HttpPut("{id}")]
        [Consumes("application/json")]
        public async Task<IActionResult> Put(int id, [FromBody] MovieRequest request, [FromHeader] string? authorization)
        {
            try
            {
                if (!authorizationService.VerifyJwt(authorization))
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                // Make sure movie exists.
                Movies? movie = await databaseConnection.GetEntityById<Movies>(id);

                if (movie is null)
                {
                    return NotFound(HttpStatusCode.NotFound.GetStatusMessage());
                }

                // Update movie parameters.
                movie.Title = request.Title;
                movie.Description = request.Description;
                movie.ReleaseDate = new DateTimeOffset(request.ReleaseDate).ToUnixTimeMilliseconds();
                movie.Genres = request.Genres is not null ? JsonConvert.SerializeObject(request.Genres) : JsonConvert.SerializeObject(Array.Empty<string>());
                await databaseConnection.Update(movie); // Better do this early so we don't mess any join tables if this is gonna throw an exception.

                // It is easier to just reconstruct each dependency instead of manually checking which one to update.
                ActorMovies?[] actorMovies = (await databaseConnection.GetEntitiesFromIdOf<Movies, ActorMovies>("movie_id", movie)).ToArray();

                foreach (ActorMovies? am in actorMovies)
                {
                    if (am is null)
                    {
                        continue;
                    }
                    await databaseConnection.Delete(am);
                }

                if (request.Actors is not null)
                {
                    foreach (int actorId in request.Actors)
                    {
                        try
                        {
                            await databaseConnection.Create(new ActorMovies
                            {
                                MovieId = movie.EntityId,
                                ActorId = actorId
                            });
                        }
                        catch (SQLiteException)
                        {
                            continue;
                        }
                    }
                }

                return NoContent();
            }
            catch (Exception)
            {
                return Problem(HttpStatusCode.InternalServerError.GetStatusMessage());
            }
        }
    }
}

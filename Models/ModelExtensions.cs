using _1DV027_API_Design.Core.Database;
using Newtonsoft;
using Newtonsoft.Json;

namespace _1DV027_API_Design.Models
{
    /// <summary>
    /// Declares a number of static extension methods.
    /// MUtilized to convert between the model DTO and the Database Entity DTO.
    /// </summary>
    public static class ModelExtensions
    {
        #region Movies
        public static Movies ToDatabaseEntity(this Movie movie)
        {
            return new Movies
            {
                EntityId = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseDate = DateTime.Parse(movie.ReleaseDate).Date.ToFileTimeUtc()
            };
        }

        public static Movie ToModel(this Movies movie)
        {
            string[]? genres;

            try
            {
                genres = JsonConvert.DeserializeObject<string[]>(movie.Genres);
            }
            catch
            {
                genres = [];
            }

            return new Movie
            {
                Id = movie.EntityId,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseDate = DateTimeOffset.FromUnixTimeMilliseconds(movie.ReleaseDate).Date.ToShortDateString(),
                Genres = genres!,
                Links = new()
                {
                    { "self", new HttpHref($"/movies/{movie.EntityId}") },
                    { "actors", new HttpHref($"/movies/{movie.EntityId}/actors") },
                    { "ratings", new HttpHref($"/movies/{movie.EntityId}/ratings") },
                }
            };
        }
        #endregion

        #region Actors
        public static Actors ToDatabaseEntity(this Actor actor)
        {
            return new Actors
            {
                EntityId = actor.Id,
                Name = actor.Name
            };
        }

        public static Actor ToModel(this Actors actor)
        {
            return new Actor
            {
                Id = actor.EntityId,
                Name = actor.Name,
                Links = new()
                {
                    { "self", new HttpHref($"/actors/{actor.EntityId}") },
                    { "movies", new HttpHref($"/actors/{actor.EntityId}/movies") },
                }
            };
        }
        #endregion

        #region Ratings
        public static Ratings ToDatabaseEntity(this Rating rating)
        {
            return new Ratings
            {
                EntityId = rating.Id,
                MovieId = rating.MovieId,
                Rating = rating.MovieRating
            };
        }

        public static Rating ToModel(this Ratings rating)
        {
            return new Rating
            {
                Id = rating.EntityId,
                MovieRating = rating.Rating,
                MovieId = rating.MovieId,
                Links = new()
                {
                    { "self", new HttpHref($"/ratings/{rating.EntityId}") },
                    { "movie", new HttpHref($"/movies/{rating.MovieId}") }
                }
            };
        }
        #endregion
    }
}

using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models
{
    public class Rating : ApiModel
    {
        [Required]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("movie_rating")]
        public float MovieRating { get; set; }

        [Required]
        [JsonPropertyName("movie_id")]
        public int MovieId { get; set; }
    }
}

using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models.Requests
{
    public class MovieRequest
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("release_date")]
        public DateTime ReleaseDate { get; set; }

        [JsonPropertyName("genres")]
        public string[]? Genres { get; set; }

        [JsonPropertyName("actors")]
        public int[]? Actors { get; set; }
    }
}

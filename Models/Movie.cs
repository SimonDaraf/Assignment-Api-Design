using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models
{
    public class Movie : ApiModel
    {
        [Required]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        [MinLength(1)]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [Required]
        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; }

        [Required]
        [JsonPropertyName("genres")]
        public string[] Genres { get; set; }
    }
}

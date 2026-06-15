using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models
{
    public class Actor : ApiModel
    {
        [Required]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        [MinLength(1)]
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}

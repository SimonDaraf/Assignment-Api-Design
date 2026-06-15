using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models
{
    public abstract class ApiModel
    {
        [JsonPropertyName("_links")]
        public Dictionary<string, HttpHref> Links { get; set; } = new();
    }
}

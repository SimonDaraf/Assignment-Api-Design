using _1DV027_API_Design.Models;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Core.Responses
{
    public class RatingResponse : ApiModel
    {
        [JsonPropertyName("ratings")]
        public Rating[] Ratings { get; set; }
    }
}

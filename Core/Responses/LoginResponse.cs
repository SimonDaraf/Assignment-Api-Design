using _1DV027_API_Design.Models;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Core.Responses
{
    public class LoginResponse : ApiModel
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }
    }
}

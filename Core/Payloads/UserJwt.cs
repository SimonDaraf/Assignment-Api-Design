using Newtonsoft.Json;

namespace _1DV027_API_Design.Core.Payloads
{
    public class UserJwt
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("iat")]
        public long Iat { get; set; }

        [JsonProperty("exp")]
        public long Exp { get; set; }
    }
}

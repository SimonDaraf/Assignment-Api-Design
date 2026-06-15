using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace _1DV027_API_Design.Models
{
    public class HttpHref
    {
        [JsonPropertyName("href")]
        public string Href { get; private set; }

        public HttpHref(string href)
        {
            Href = href;
        }
    }
}

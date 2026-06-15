using _1DV027_API_Design.Core.Payloads;
using JWT.Algorithms;
using JWT.Builder;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace _1DV027_API_Design.Services
{
    public class JwtAuthorizationService : IAuthorizationService
    {
        private readonly IConfiguration configuration;
        private const string BEARER_REGEX = @"^Bearer\s+(.*)";

        public JwtAuthorizationService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GenerateJwt(UserJwt payload)
        {
            return JwtBuilder.Create()
                .WithAlgorithm(new HMACSHA256Algorithm())
                .WithSecret(configuration["JWT:SECRET"])
                .AddClaim("id", payload.Id)
                .AddClaim("name", payload.Name)
                .AddClaim("iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                .AddClaim("exp", DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds())
                .Encode();
        }

        public bool VerifyJwt(string? token)
        {
            try
            {
                if (token is null || token.Equals(string.Empty) || !Regex.IsMatch(token, BEARER_REGEX))
                {
                    return false;
                }

                // Remove 'Bearer', trim for safety.
                token = token.Replace("Bearer ", "").Trim();

                string decoded = JwtBuilder.Create()
                    .WithAlgorithm(new HMACSHA256Algorithm())
                    .WithSecret(configuration["JWT:SECRET"])
                    .MustVerifySignature()
                    .Decode(token);

                UserJwt? jwt = JsonConvert.DeserializeObject<UserJwt>(decoded);

                if (jwt is null)
                {
                    return false;
                }

                if (jwt.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
                {
                    return false;
                }

                return true;
            }
            catch (Exception)
            {
                // Authorization failed.
                return false;
            }
        }
    }
}

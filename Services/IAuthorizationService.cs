using _1DV027_API_Design.Core.Database;
using _1DV027_API_Design.Core.Payloads;

namespace _1DV027_API_Design.Services
{
    /// <summary>
    /// Represents a general form of JWT Authorization.
    /// </summary>
    public interface IAuthorizationService
    {
        /// <summary>
        /// Generates a JWT token with given payload.
        /// </summary>
        public string GenerateJwt(UserJwt payload);

        /// <summary>
        /// Verifies the given JWT token.
        /// </summary>
        public bool VerifyJwt(string? token);
    }
}

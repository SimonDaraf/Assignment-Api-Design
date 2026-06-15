using _1DV027_API_Design.Core.Database;
using _1DV027_API_Design.Core.Responses;
using _1DV027_API_Design.Models;
using _1DV027_API_Design.Services;
using Microsoft.AspNetCore.Mvc;
using SQLite;
using System.Net;

namespace _1DV027_API_Design.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> logger;
        private readonly IDatabaseConnection databaseConnection;
        private readonly IEncryptionService encryptionService;
        private readonly IAuthorizationService authorizationService;

        public UserController(ILogger<UserController> logger, IDatabaseConnection databaseConnection, 
            IEncryptionService encryptionService, IAuthorizationService authorizationService)
        {
            this.logger = logger;
            this.databaseConnection = databaseConnection;
            this.encryptionService = encryptionService;
            this.authorizationService = authorizationService;
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        [HttpPost("register")]
        [Consumes("application/json")]
        public async Task<IActionResult> Register([FromBody] User? user)
        {
            if (user is null)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }

            try
            {
                string passwordHash = encryptionService.Hash(user.Password);
                await databaseConnection.Create(new Users
                {
                    Name = user.Name,
                    Password = passwordHash
                });

                return Created();
            }
            catch (SQLiteException)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
        }

        /// <summary>
        /// Authorizes a user.
        /// </summary>
        [HttpPost("login")]
        [Consumes("application/json")]
        public async Task<IActionResult> Login([FromBody] User? user)
        {
            if (user is null)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }

            try
            {
                Users? existingUser = await databaseConnection.GetEntityWhereColumnEquals<Users, string>("name", user.Name);
                if (existingUser is null)
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                if (!encryptionService.VerifyHash(user.Password, existingUser.Password))
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                string token = authorizationService.GenerateJwt(new Core.Payloads.UserJwt
                {
                    Id = existingUser.EntityId,
                    Name = existingUser.Name
                });

                return Ok(new LoginResponse
                {
                    Token = token,
                    Links =
                    {
                        { "movies", new HttpHref("/movies") },
                        { "actors", new HttpHref("/actors") },
                        { "ratings", new HttpHref("/ratings") },
                    }
                });
            }
            catch (SQLiteException)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
        }

        [HttpDelete]
        [Consumes("application/json")]
        public async Task<IActionResult> Delete([FromBody] User? user)
        {
            if (user is null)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }

            try
            {
                Users? existingUser = await databaseConnection.GetEntityWhereColumnEquals<Users, string>("name", user.Name);
                if (existingUser is null)
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                // Basically a user needs to login to delete themselves.
                if (!encryptionService.VerifyHash(user.Password, existingUser.Password))
                {
                    return Unauthorized(HttpStatusCode.Unauthorized.GetStatusMessage());
                }

                await databaseConnection.Delete(existingUser);

                return NoContent();
            }
            catch (SQLiteException)
            {
                return BadRequest(HttpStatusCode.BadRequest.GetStatusMessage());
            }
        }
    }
}

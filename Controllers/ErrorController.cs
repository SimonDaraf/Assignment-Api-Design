using _1DV027_API_Design.Core.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace _1DV027_API_Design.Controllers
{
    public class ErrorController : ControllerBase
    {
        [Route("/error-development")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult ErrorDevelopmentRoute([FromServices] IHostEnvironment env)
        {
            IExceptionHandlerFeature exceptionHandlerFeature = HttpContext.Features.Get<IExceptionHandlerFeature>()!;

            return Problem(detail: exceptionHandlerFeature.Error.StackTrace,
                           title: exceptionHandlerFeature.Error.Message);
        }

        [Route("/error")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult ErrorRoute()
        {
            return Problem(HttpStatusCode.InternalServerError.GetStatusMessage());
        }
    }
}

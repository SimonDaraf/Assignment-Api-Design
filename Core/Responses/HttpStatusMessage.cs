using System.Net;

namespace _1DV027_API_Design.Core.Responses
{
    public static class HttpStatusMessage
    {
        public static string GetStatusMessage(this HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.OK => "Ok.",
                HttpStatusCode.Created => "The resource has been created.",
                HttpStatusCode.NotFound => "Resource not found.",
                HttpStatusCode.BadRequest => "The request cannot or will not be processed due to something that is perceived to be a client error (for example, validation error).",
                HttpStatusCode.Forbidden => "The request contained valid data and was understood by the server, but the server is refusing action due to the authenticated user not having the necessary permissions for the resource.",
                HttpStatusCode.Unauthorized => "Access token invalid or not provided.",
                HttpStatusCode.InternalServerError => "An unexpected condition was encountered.",
                _ => "",
            };
        }
    }
}

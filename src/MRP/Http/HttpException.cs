namespace MRP.Http;

// Thrown anywhere in the app; the server turns it into an error response.
public class HttpException : Exception
{
    public int StatusCode { get; }

    public HttpException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
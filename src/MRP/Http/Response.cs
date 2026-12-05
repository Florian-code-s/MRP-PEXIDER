namespace MRP.Http;

public class Response
{
    public int StatusCode { get; }
    public object? Body { get; }

    public Response(int statusCode, object? body = null)
    {
        StatusCode = statusCode;
        Body = body;
    }

    public static Response Ok(object? body = null) => new(200, body);
    public static Response Created(object? body = null) => new(201, body);
    public static Response NoContent() => new(204);
    public static Response Error(int statusCode, string message) => new(statusCode, new { error = message });
}
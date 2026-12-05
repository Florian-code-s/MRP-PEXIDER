using System.Collections.Specialized;
using System.Net;
using System.Text.Json;

namespace MRP.Http;

public class Request
{
    public string Method { get; }
    public string Path { get; }
    public string Body { get; }
    public NameValueCollection Headers { get; }
    public NameValueCollection Query { get; }
    public Dictionary<string, string> PathParams { get; set; } = new();

    public Request(HttpListenerRequest raw)
    {
        Method = raw.HttpMethod.ToUpperInvariant();
        Path = NormalizePath(raw.Url!.AbsolutePath);
        Headers = raw.Headers;
        Query = raw.QueryString;
        using var reader = new StreamReader(raw.InputStream, raw.ContentEncoding);
        Body = reader.ReadToEnd();
    }

    // Second constructor so unit tests can build requests without a real server.
    public Request(string method, string path, string body = "",
                   NameValueCollection? headers = null, NameValueCollection? query = null)
    {
        Method = method.ToUpperInvariant();
        Path = NormalizePath(path);
        Body = body;
        Headers = headers ?? new NameValueCollection();
        Query = query ?? new NameValueCollection();
    }

    public string? BearerToken
    {
        get
        {
            var header = Headers["Authorization"];
            if (header != null && header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return header.Substring(7).Trim();
            return null;
        }
    }

    public T ReadJson<T>()
    {
        if (string.IsNullOrWhiteSpace(Body))
            throw new HttpException(400, "Request body is empty");
        try
        {
            return JsonSerializer.Deserialize<T>(Body, JsonConfig.Options)
                   ?? throw new HttpException(400, "Invalid JSON body");
        }
        catch (JsonException)
        {
            throw new HttpException(400, "Invalid JSON body");
        }
    }

    public int GetIntParam(string name)
    {
        if (PathParams.TryGetValue(name, out var value) && int.TryParse(value, out var number))
            return number;
        throw new HttpException(400, $"Invalid path parameter '{name}'");
    }

    private static string NormalizePath(string path)
    {
        var trimmed = path.TrimEnd('/');
        return trimmed.Length == 0 ? "/" : trimmed;
    }
}
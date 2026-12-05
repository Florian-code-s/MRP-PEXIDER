namespace MRP.Http;

public delegate Response RouteHandler(Request request);

public class Router
{
    private record Route(string Method, string[] Segments, RouteHandler Handler);

    private readonly List<Route> _routes = new();

    public void Get(string pattern, RouteHandler handler) => Add("GET", pattern, handler);
    public void Post(string pattern, RouteHandler handler) => Add("POST", pattern, handler);
    public void Put(string pattern, RouteHandler handler) => Add("PUT", pattern, handler);
    public void Delete(string pattern, RouteHandler handler) => Add("DELETE", pattern, handler);

    public void Add(string method, string pattern, RouteHandler handler)
    {
        _routes.Add(new Route(method.ToUpperInvariant(), Split(pattern), handler));
    }

    public Response Handle(Request request)
    {
        var segments = Split(request.Path);
        var pathMatched = false;

        foreach (var route in _routes)
        {
            var parameters = Match(route.Segments, segments);
            if (parameters == null) continue;

            pathMatched = true;
            if (route.Method != request.Method) continue;

            request.PathParams = parameters;
            return route.Handler(request);
        }

        return pathMatched
            ? Response.Error(405, "Method not allowed")
            : Response.Error(404, "Route not found");
    }

    private static string[] Split(string path) =>
        path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    // Matches "/api/media/{id}" against "/api/media/5" and returns { id = "5" }.
    private static Dictionary<string, string>? Match(string[] pattern, string[] actual)
    {
        if (pattern.Length != actual.Length) return null;

        var parameters = new Dictionary<string, string>();
        for (var i = 0; i < pattern.Length; i++)
        {
            if (pattern[i].StartsWith('{') && pattern[i].EndsWith('}'))
                parameters[pattern[i][1..^1]] = actual[i];
            else if (!string.Equals(pattern[i], actual[i], StringComparison.OrdinalIgnoreCase))
                return null;
        }
        return parameters;
    }
}
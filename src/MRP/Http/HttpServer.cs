using System.Net;
using System.Text;
using System.Text.Json;

namespace MRP.Http;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly Router _router;

    public HttpServer(string prefix, Router router)
    {
        _listener.Prefixes.Add(prefix);
        _router = router;
    }

        public async Task StartAsync()
    {
        _listener.Start();
        Console.WriteLine($"Server listening on {string.Join(", ", _listener.Prefixes)}");

        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                break; // listener was stopped
            }
            _ = Task.Run(() => HandleContext(context)); // each request on its own task
        }

        Console.WriteLine("Server stopped");
    }

    public void Stop()
    {
        if (_listener.IsListening) _listener.Stop();
        _listener.Close();
    }

    private void HandleContext(HttpListenerContext context)
    {
        Response response;
        try
        {
            var request = new Request(context.Request);
            response = _router.Handle(request);
        }
        catch (HttpException ex)
        {
            response = Response.Error(ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            response = Response.Error(500, "Internal server error");
        }

        Console.WriteLine($"{context.Request.HttpMethod} {context.Request.Url?.AbsolutePath} -> {response.StatusCode}");
        WriteResponse(context.Response, response);
    }

    private static void WriteResponse(HttpListenerResponse raw, Response response)
    {
        raw.StatusCode = response.StatusCode;
        if (response.Body != null)
        {
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response.Body, JsonConfig.Options));
            raw.ContentType = "application/json; charset=utf-8";
            raw.ContentLength64 = bytes.Length;
            raw.OutputStream.Write(bytes);
        }
        raw.Close();
    }
}
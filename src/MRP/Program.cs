using MRP.Controllers;
using MRP.Data;
using MRP.Http;
using MRP.Repositories;
using MRP.Services;

var connectionString = Environment.GetEnvironmentVariable("MRP_DB")
    ?? "Host=localhost;Port=5432;Username=mrp;Password=mrp;Database=mrp";

var db = new Database(connectionString);

var userRepository = new UserRepository(db);
var tokenRepository = new TokenRepository(db);
var mediaRepository = new MediaRepository(db);

var authService = new AuthService(userRepository, tokenRepository);
var mediaService = new MediaService(mediaRepository);

var router = new Router();
router.Get("/api/health", _ => Response.Ok(new { status = "ok" }));
new UserController(authService).RegisterRoutes(router);
new MediaController(authService, mediaService).RegisterRoutes(router);

var port = Environment.GetEnvironmentVariable("MRP_PORT") ?? "8080";
var server = new HttpServer($"http://localhost:{port}/", router);

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // let the server shut down cleanly instead of killing the process
    server.Stop();
};

await server.StartAsync();
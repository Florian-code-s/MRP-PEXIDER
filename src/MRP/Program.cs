using MRP.Http;

var router = new Router();
router.Get("/api/health", _ => Response.Ok(new { status = "ok" }));

var server = new HttpServer("http://localhost:8080/", router);
await server.StartAsync();
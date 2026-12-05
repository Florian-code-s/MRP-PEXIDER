using MRP.Http;
using MRP.Models;
using MRP.Services;

namespace MRP.Controllers;

public class UserController
{
    private readonly AuthService _auth;

    public UserController(AuthService auth)
    {
        _auth = auth;
    }

    public void RegisterRoutes(Router router)
    {
        router.Post("/api/users/register", Register);
        router.Post("/api/users/login", Login);
    }

    private Response Register(Request request)
    {
        var user = _auth.Register(request.ReadJson<UserCredentials>());
        return Response.Created(new { user.Id, user.Username });
    }

    private Response Login(Request request)
    {
        var token = _auth.Login(request.ReadJson<UserCredentials>());
        return Response.Ok(new { token });
    }
}
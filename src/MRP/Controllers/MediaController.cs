using MRP.Http;
using MRP.Models;
using MRP.Services;

namespace MRP.Controllers;

public class MediaController
{
    private readonly AuthService _auth;
    private readonly MediaService _media;

    public MediaController(AuthService auth, MediaService media)
    {
        _auth = auth;
        _media = media;
    }

    public void RegisterRoutes(Router router)
    {
        router.Get("/api/media", GetAll);
        router.Post("/api/media", Create);
        router.Get("/api/media/{id}", GetById);
        router.Put("/api/media/{id}", Update);
        router.Delete("/api/media/{id}", Delete);
    }

    private Response GetAll(Request request)
    {
        _auth.Authenticate(request.BearerToken);
        return Response.Ok(_media.GetAll());
    }

    private Response GetById(Request request)
    {
        _auth.Authenticate(request.BearerToken);
        return Response.Ok(_media.GetById(request.GetIntParam("id")));
    }

    private Response Create(Request request)
    {
        var user = _auth.Authenticate(request.BearerToken);
        var entry = _media.Create(request.ReadJson<MediaInput>(), user);
        return Response.Created(entry);
    }

    private Response Update(Request request)
    {
        var user = _auth.Authenticate(request.BearerToken);
        var entry = _media.Update(request.GetIntParam("id"), request.ReadJson<MediaInput>(), user);
        return Response.Ok(entry);
    }

    private Response Delete(Request request)
    {
        var user = _auth.Authenticate(request.BearerToken);
        _media.Delete(request.GetIntParam("id"), user);
        return Response.NoContent();
    }
}
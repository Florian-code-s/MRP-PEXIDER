using MRP.Http;
using MRP.Models;
using MRP.Repositories;

namespace MRP.Services;

public class MediaService
{
    private readonly IMediaRepository _media;

    public MediaService(IMediaRepository media)
    {
        _media = media;
    }

    public List<MediaEntry> GetAll() => _media.GetAll();

    public MediaEntry GetById(int id) =>
        _media.GetById(id) ?? throw new HttpException(404, "Media entry not found");

    public MediaEntry Create(MediaInput input, User creator)
    {
        var entry = new MediaEntry { CreatorId = creator.Id };
        ApplyInput(entry, input);
        return _media.Create(entry);
    }

    public MediaEntry Update(int id, MediaInput input, User user)
    {
        var entry = GetById(id);
        EnsureCreator(entry, user);
        ApplyInput(entry, input);
        return _media.Update(entry) ?? throw new HttpException(404, "Media entry not found");
    }

    public void Delete(int id, User user)
    {
        var entry = GetById(id);
        EnsureCreator(entry, user);
        _media.Delete(id);
    }

    private static void EnsureCreator(MediaEntry entry, User user)
    {
        if (entry.CreatorId != user.Id)
            throw new HttpException(403, "Only the creator can modify this media entry");
    }

    private static void ApplyInput(MediaEntry entry, MediaInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new HttpException(400, "Title is required");
        if (input.Title.Trim().Length > 255)
            throw new HttpException(400, "Title must be at most 255 characters");
        if (string.IsNullOrWhiteSpace(input.MediaType)
            || int.TryParse(input.MediaType, out _)
            || !Enum.TryParse<MediaType>(input.MediaType, ignoreCase: true, out var mediaType))
            throw new HttpException(400, "mediaType must be movie, series or game");
        if (input.ReleaseYear is < 1800 or > 2100)
            throw new HttpException(400, "releaseYear is invalid");
        if (input.AgeRestriction is < 0 or > 21)
            throw new HttpException(400, "ageRestriction must be between 0 and 21");

        entry.Title = input.Title.Trim();
        entry.Description = input.Description;
        entry.MediaType = mediaType;
        entry.ReleaseYear = input.ReleaseYear;
        entry.Genres = input.Genres?
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Select(g => g.Trim().ToLowerInvariant())
            .ToList() ?? new List<string>();
        entry.AgeRestriction = input.AgeRestriction;
    }
}
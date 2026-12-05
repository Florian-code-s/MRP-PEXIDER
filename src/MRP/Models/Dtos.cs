namespace MRP.Models;

public record UserCredentials(string? Username, string? Password);

public record MediaInput(
    string? Title,
    string? Description,
    string? MediaType,
    int? ReleaseYear,
    List<string>? Genres,
    int? AgeRestriction);

public record RatingInput(int? Stars, string? Comment);
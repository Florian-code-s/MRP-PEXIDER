using System.Text.Json.Serialization;

namespace MRP.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;

    [JsonIgnore] // never send the hash to the client
    public string PasswordHash { get; set; } = string.Empty;

    public string? Email { get; set; }
    public string? FavoriteGenre { get; set; }
    public DateTime CreatedAt { get; set; }
}
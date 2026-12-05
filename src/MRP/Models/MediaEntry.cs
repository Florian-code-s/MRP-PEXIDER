namespace MRP.Models;

public class MediaEntry
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MediaType MediaType { get; set; }
    public int? ReleaseYear { get; set; }
    public List<string> Genres { get; set; } = new();
    public int? AgeRestriction { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreatedAt { get; set; }
}
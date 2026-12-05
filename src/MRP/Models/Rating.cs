namespace MRP.Models;

public class Rating
{
    public int Id { get; set; }
    public int MediaId { get; set; }
    public int UserId { get; set; }
    public int Stars { get; set; }          // 1-5
    public string? Comment { get; set; }
    public bool CommentConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
}
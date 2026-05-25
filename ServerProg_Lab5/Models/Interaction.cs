namespace ServerProg_Lab5.Models;

public class Interaction
{
    public int InteractionId { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public InteractionType InteractionType { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Content { get; set; }

    public User User { get; set; } = null!;
    public Post Post { get; set; } = null!;
}

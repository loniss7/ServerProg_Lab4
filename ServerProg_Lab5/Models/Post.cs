namespace ServerProg_Lab5.Models;

public class Post
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public PostType PostType { get; set; }
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public string? AltText { get; set; }
    public string? ThumbnailUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? ParentPostId { get; set; }

    public User User { get; set; } = null!;
    public Post? ParentPost { get; set; }
    public ICollection<Post> Replies { get; set; } = new List<Post>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    public Event? Event { get; set; }
}

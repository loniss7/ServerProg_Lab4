namespace ServerProg_Lab5.ViewModels;

public class FeedItemViewModel
{
    public int PostId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string RelativeTime { get; set; } = string.Empty;
    public string PostType { get; set; } = "text";
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public string? AltText { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsEvent { get; set; }
    public DateTime? EventTime { get; set; }
    public string? EventLocation { get; set; }
    public string? EventHostOrg { get; set; }
    public int EventRsvpCount { get; set; }
    public int? EventMaxCapacity { get; set; }
    public int CommentsCount { get; set; }
    public int ReribbsCount { get; set; }
    public int LikesCount { get; set; }
    public int RsvpsCount { get; set; }
}

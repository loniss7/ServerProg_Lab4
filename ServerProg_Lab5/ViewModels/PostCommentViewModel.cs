namespace ServerProg_Lab5.ViewModels;

public class PostCommentViewModel
{
    public string DisplayName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string RelativeTime { get; set; } = string.Empty;
}

namespace ServerProg_Lab5.ViewModels;

public class ProfileViewModel
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public List<FeedItemViewModel> Posts { get; set; } = new();
    public List<TrendingPondViewModel> TrendingPonds { get; set; } = new();
    public List<UpcomingEventViewModel> UpcomingEvents { get; set; } = new();
}

namespace ServerProg_Lab5.ViewModels;

public class FeedIndexViewModel
{
    public List<FeedItemViewModel> Items { get; set; } = new();
    public List<TrendingPondViewModel> TrendingPonds { get; set; } = new();
    public List<UpcomingEventViewModel> UpcomingEvents { get; set; } = new();
    public string? SelectedPondTag { get; set; }
}

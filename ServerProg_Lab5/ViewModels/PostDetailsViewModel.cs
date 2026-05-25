namespace ServerProg_Lab5.ViewModels;

public class PostDetailsViewModel
{
    public FeedItemViewModel Post { get; set; } = new();
    public List<PostCommentViewModel> Comments { get; set; } = new();
    public List<TrendingPondViewModel> TrendingPonds { get; set; } = new();
    public List<UpcomingEventViewModel> UpcomingEvents { get; set; } = new();
}

using ServerProg_Lab5.ViewModels;

namespace ServerProg_Lab5.Services;

public interface IFeedService
{
    Task<FeedIndexViewModel> GetFeedAsync(CancellationToken cancellationToken = default);
    Task<FeedItemViewModel?> GetPostAsync(int postId, CancellationToken cancellationToken = default);
    Task<PostDetailsViewModel?> GetPostDetailsAsync(int postId, CancellationToken cancellationToken = default);
    Task<ProfileViewModel?> GetProfileAsync(string? username, CancellationToken cancellationToken = default);
    Task<FeedIndexViewModel> GetPondAsync(string tag, CancellationToken cancellationToken = default);
    Task<string?> GetTopTrendingPondTagAsync(CancellationToken cancellationToken = default);
}

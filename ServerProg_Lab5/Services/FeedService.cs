using Microsoft.EntityFrameworkCore;
using ServerProg_Lab5.Data;
using ServerProg_Lab5.Models;
using ServerProg_Lab5.ViewModels;

namespace ServerProg_Lab5.Services;

public class FeedService(AppDbContext dbContext) : IFeedService
{
    public async Task<FeedIndexViewModel> GetFeedAsync(CancellationToken cancellationToken = default)
    {
        var items = await BuildFeedQuery(dbContext.Posts.AsNoTracking())
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        EnrichFeedItems(items);

        return new FeedIndexViewModel
        {
            Items = items,
            TrendingPonds = await GetTrendingPondsAsync(cancellationToken),
            UpcomingEvents = await GetUpcomingEventsAsync(cancellationToken)
        };
    }

    public async Task<FeedIndexViewModel> GetPondAsync(string tag, CancellationToken cancellationToken = default)
    {
        var normalizedTag = ContentFormatter.NormalizeTag(tag);
        if (string.IsNullOrWhiteSpace(normalizedTag))
        {
            return new FeedIndexViewModel
            {
                Items = new List<FeedItemViewModel>(),
                TrendingPonds = await GetTrendingPondsAsync(cancellationToken),
                UpcomingEvents = await GetUpcomingEventsAsync(cancellationToken),
                SelectedPondTag = null
            };
        }

        var items = await BuildFeedQuery(dbContext.Posts.AsNoTracking()
                .Where(p => p.PostTags.Any(pt => pt.Tag.Name == normalizedTag)))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        EnrichFeedItems(items);

        return new FeedIndexViewModel
        {
            Items = items,
            TrendingPonds = await GetTrendingPondsAsync(cancellationToken),
            UpcomingEvents = await GetUpcomingEventsAsync(cancellationToken),
            SelectedPondTag = normalizedTag
        };
    }

    public async Task<string?> GetTopTrendingPondTagAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.PostTags.AsNoTracking()
            .GroupBy(pt => pt.Tag.Name)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Select(group => group.Key)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<FeedItemViewModel?> GetPostAsync(int postId, CancellationToken cancellationToken = default)
    {
        var item = await BuildFeedQuery(dbContext.Posts.AsNoTracking().Where(p => p.PostId == postId))
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
        {
            return null;
        }

        EnrichFeedItem(item);
        return item;
    }

    public async Task<PostDetailsViewModel?> GetPostDetailsAsync(int postId, CancellationToken cancellationToken = default)
    {
        var post = await GetPostAsync(postId, cancellationToken);
        if (post is null)
        {
            return null;
        }

        var comments = await dbContext.Interactions.AsNoTracking()
            .Where(i => i.PostId == postId && i.InteractionType == InteractionType.Comment)
            .OrderBy(i => i.CreatedAt)
            .Select(i => new PostCommentViewModel
            {
                DisplayName = i.User.DisplayName,
                Username = i.User.UserName ?? string.Empty,
                AvatarUrl = i.User.AvatarUrl,
                Content = i.Content ?? string.Empty,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync(cancellationToken);

        foreach (var comment in comments)
        {
            comment.RelativeTime = ContentFormatter.FormatRelativeTime(comment.CreatedAt);
        }

        return new PostDetailsViewModel
        {
            Post = post,
            Comments = comments,
            TrendingPonds = await GetTrendingPondsAsync(cancellationToken),
            UpcomingEvents = await GetUpcomingEventsAsync(cancellationToken)
        };
    }

    public async Task<ProfileViewModel?> GetProfileAsync(string? username, CancellationToken cancellationToken = default)
    {
        var user = string.IsNullOrWhiteSpace(username)
            ? await dbContext.Users.AsNoTracking().OrderBy(u => u.Id).FirstOrDefaultAsync(cancellationToken)
            : await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == username, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var posts = await BuildFeedQuery(dbContext.Posts.AsNoTracking().Where(p => p.UserId == user.Id))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        EnrichFeedItems(posts);

        return new ProfileViewModel
        {
            UserId = user.Id,
            Username = user.UserName ?? string.Empty,
            DisplayName = user.DisplayName,
            AvatarUrl = user.AvatarUrl,
            Bio = user.Bio,
            Posts = posts,
            TrendingPonds = await GetTrendingPondsAsync(cancellationToken),
            UpcomingEvents = await GetUpcomingEventsAsync(cancellationToken)
        };
    }

    internal static IQueryable<FeedItemViewModel> BuildFeedQuery(IQueryable<Post> posts)
    {
        return posts.Select(post => new FeedItemViewModel
        {
            PostId = post.PostId,
            DisplayName = post.User.DisplayName,
            Username = post.User.UserName ?? string.Empty,
            AvatarUrl = post.User.AvatarUrl,
            Content = post.Content,
            CreatedAt = post.CreatedAt,
            PostType = post.PostType.ToString().ToLowerInvariant(),
            MediaUrl = post.MediaUrl,
            MediaType = post.MediaType,
            AltText = post.AltText,
            ThumbnailUrl = post.ThumbnailUrl,
            IsEvent = post.Event != null,
            EventTime = post.Event != null ? post.Event.EventTime : null,
            EventLocation = post.Event != null ? post.Event.Location : null,
            EventHostOrg = post.Event != null ? post.Event.HostOrg : null,
            EventRsvpCount = post.Event != null ? post.Event.RsvpCount : 0,
            EventMaxCapacity = post.Event != null ? post.Event.MaxCapacity : null,
            CommentsCount = post.Interactions.Count(i => i.InteractionType == InteractionType.Comment),
            ReribbsCount = post.Interactions.Count(i => i.InteractionType == InteractionType.Reribb),
            LikesCount = post.Interactions.Count(i => i.InteractionType == InteractionType.Like),
            RsvpsCount = post.Interactions.Count(i => i.InteractionType == InteractionType.Rsvp)
        });
    }

    private static void EnrichFeedItems(List<FeedItemViewModel> items)
    {
        foreach (var item in items)
        {
            EnrichFeedItem(item);
        }
    }

    private static void EnrichFeedItem(FeedItemViewModel item)
    {
        item.RelativeTime = ContentFormatter.FormatRelativeTime(item.CreatedAt);
        item.ContentHtml = ContentFormatter.HighlightTags(item.Content);
    }

    private async Task<List<TrendingPondViewModel>> GetTrendingPondsAsync(CancellationToken cancellationToken)
    {
        var trendingFromTags = await dbContext.PostTags.AsNoTracking()
            .GroupBy(pt => pt.Tag.Name)
            .Select(group => new TrendingPondViewModel
            {
                Tag = group.Key,
                PostsCount = group.Count()
            })
            .OrderByDescending(x => x.PostsCount)
            .ThenBy(x => x.Tag)
            .Take(6)
            .ToListAsync(cancellationToken);

        if (trendingFromTags.Count > 0)
        {
            return trendingFromTags;
        }

        return [];
    }

    private async Task<List<UpcomingEventViewModel>> GetUpcomingEventsAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var events = await dbContext.Events.AsNoTracking()
            .Where(e => e.EventTime >= now)
            .OrderBy(e => e.EventTime)
            .Take(3)
            .Select(e => new
            {
                e.PostId,
                e.EventTime,
                e.Location,
                PostContent = e.Post.Content
            })
            .ToListAsync(cancellationToken);

        var upcoming = events.Select(e => new UpcomingEventViewModel
            {
                PostId = e.PostId,
                MonthAbbr = e.EventTime.ToString("MMM").ToUpperInvariant(),
                Day = e.EventTime.Day,
                Title = BuildEventTitle(e.PostContent),
                LocationAndTime = $"{e.Location} · {e.EventTime.ToLocalTime():h:mmtt}"
            })
            .ToList();

        if (upcoming.Count > 0)
        {
            return upcoming;
        }

        return
        [
            new UpcomingEventViewModel
            {
                PostId = 0,
                MonthAbbr = "MAR",
                Day = 15,
                Title = "Career Fair Prep",
                LocationAndTime = "Career Center · 3PM"
            }
        ];
    }

    private static string BuildEventTitle(string postContent)
    {
        var title = string.IsNullOrWhiteSpace(postContent) ? "Upcoming Event" : postContent.Trim();
        if (title.Length > 60)
        {
            title = $"{title[..57].TrimEnd()}...";
        }

        return title;
    }
}

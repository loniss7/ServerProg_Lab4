using Microsoft.AspNetCore.Mvc;
using ServerProg_Lab5.Services;

namespace ServerProg_Lab5.Controllers;

public class FeedController(IFeedService feedService) : Controller
{
    [HttpGet("feed")]
    [HttpGet("feed.html")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await feedService.GetFeedAsync(cancellationToken);
        return View(model);
    }

    [HttpGet("feed/post/{postId:int}")]
    public async Task<IActionResult> Post(int postId, CancellationToken cancellationToken)
    {
        var model = await feedService.GetPostDetailsAsync(postId, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpGet("ponds/{tag}")]
    [HttpGet("tags/{tag}")]
    public async Task<IActionResult> Pond(string tag, CancellationToken cancellationToken)
    {
        var model = await feedService.GetPondAsync(tag, cancellationToken);
        return View("Index", model);
    }

    [HttpGet("ponds")]
    [HttpGet("tags")]
    public async Task<IActionResult> TopPond(CancellationToken cancellationToken)
    {
        var topTag = await feedService.GetTopTrendingPondTagAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(topTag))
        {
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(Pond), new { tag = topTag });
    }

    [HttpGet("post.html")]
    public async Task<IActionResult> PostHtml(CancellationToken cancellationToken)
    {
        var feed = await feedService.GetFeedAsync(cancellationToken);
        var firstPostId = feed.Items.OrderBy(p => p.PostId).Select(p => p.PostId).FirstOrDefault();

        if (firstPostId == 0)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Post), new { postId = firstPostId });
    }
}

using Microsoft.AspNetCore.Mvc;
using ServerProg_Lab5.Services;

namespace ServerProg_Lab5.Controllers;

public class ProfileController(IFeedService feedService) : Controller
{
    [HttpGet("profile/{username?}")]
    [HttpGet("profile.html")]
    public async Task<IActionResult> Index(string? username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username) && User.Identity?.IsAuthenticated == true)
        {
            username = User.Identity.Name;
        }

        var model = await feedService.GetProfileAsync(username, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerProg_Lab5.Data;
using ServerProg_Lab5.Models;
using ServerProg_Lab5.ViewModels;

namespace ServerProg_Lab5.Controllers;

[AllowAnonymous]
public class AccountController(
    AppDbContext dbContext,
    IPasswordHasher<User> passwordHasher) : Controller
{
    [HttpGet("account/login")]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return LocalOrDefaultRedirect(returnUrl);
        }

        return View("Login", new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("account/login")]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Login", model);
        }

        var normalized = model.Email.Trim().ToUpperInvariant();
        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.NormalizedEmail == normalized || x.NormalizedUserName == normalized, cancellationToken);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View("Login", model);
        }

        var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash ?? string.Empty, model.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View("Login", model);
        }

        await SignInUserAsync(user);

        return LocalOrDefaultRedirect(model.ReturnUrl);
    }

    [HttpGet("account/register")]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return LocalOrDefaultRedirect(returnUrl);
        }

        return View("Register", new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost("account/register")]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Register", model);
        }

        var normalizedEmail = model.Email.Trim().ToUpperInvariant();
        var emailExists = await dbContext.Users.AnyAsync(x => x.NormalizedEmail == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already used.");
            return View("Register", model);
        }

        var username = await BuildUniqueUserNameAsync(model.Email, cancellationToken);
        var normalizedUsername = username.ToUpperInvariant();

        var user = new User
        {
            UserName = username,
            NormalizedUserName = normalizedUsername,
            DisplayName = model.DisplayName.Trim(),
            Email = model.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            Bio = null,
            AvatarUrl = $"https://i.pravatar.cc/100?u={Uri.EscapeDataString(username)}@pravatar.com",
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            SecurityStamp = Guid.NewGuid().ToString("N"),
            ConcurrencyStamp = Guid.NewGuid().ToString("N"),
            LockoutEnabled = false,
            AccessFailedCount = 0
        };

        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        await SignInUserAsync(user);

        return LocalOrDefaultRedirect(model.ReturnUrl);
    }

    [Authorize]
    [HttpGet("account/logout")]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        var referer = Request.Headers.Referer.ToString();
        if (Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
        {
            var localPath = refererUri.PathAndQuery;
            if (Url.IsLocalUrl(localPath))
            {
                return LocalRedirect(localPath);
            }
        }

        return RedirectToAction("Index", "Feed");
    }

    private async Task<string> BuildUniqueUserNameAsync(string email, CancellationToken cancellationToken)
    {
        var baseName = email.Split('@', StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(baseName))
        {
            baseName = "frogger";
        }

        var candidate = baseName;
        var index = 1;
        while (await dbContext.Users.AnyAsync(x => x.NormalizedUserName == candidate.ToUpperInvariant(), cancellationToken))
        {
            index++;
            candidate = $"{baseName}{index}";
        }

        return candidate;
    }

    private async Task SignInUserAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new("display_name", user.DisplayName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
            });
    }

    private IActionResult LocalOrDefaultRedirect(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Feed");
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerProg_Lab5.Data;
using ServerProg_Lab5.Models;
using ServerProg_Lab5.Services;

namespace ServerProg_Lab5.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class ApiController(AppDbContext dbContext) : ControllerBase
{
    [HttpPost("posts")]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request, CancellationToken cancellationToken)
    {
        var content = (request.Content ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            return BadRequest(new { error = "Post content is required." });
        }

        if (content.Length > 1000)
        {
            return BadRequest(new { error = "Post is too long." });
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var post = new Post
        {
            UserId = userId.Value,
            Content = content,
            PostType = PostType.Text,
            CreatedAt = DateTime.UtcNow,
            ParentPostId = request.ParentPostId
        };

        dbContext.Posts.Add(post);
        await dbContext.SaveChangesAsync(cancellationToken);

        var tags = ContentFormatter.ExtractTags(content).ToList();
        var tagEntities = new List<Tag>();
        if (tags.Count > 0)
        {
            var existingTags = await dbContext.Tags
                .Where(t => tags.Contains(t.Name))
                .ToDictionaryAsync(t => t.Name, t => t, cancellationToken);

            foreach (var tagName in tags)
            {
                if (existingTags.TryGetValue(tagName, out var existing))
                {
                    tagEntities.Add(existing);
                    continue;
                }

                var created = new Tag
                {
                    Name = tagName,
                    CreatedAt = DateTime.UtcNow
                };
                dbContext.Tags.Add(created);
                tagEntities.Add(created);
                existingTags[tagName] = created;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            foreach (var tag in tagEntities)
            {
                var linkExists = await dbContext.PostTags.AnyAsync(pt => pt.PostId == post.PostId && pt.TagId == tag.TagId, cancellationToken);
                if (!linkExists)
                {
                    dbContext.PostTags.Add(new PostTag
                    {
                        PostId = post.PostId,
                        TagId = tag.TagId
                    });
                }
            }
        }

        if (tags.Count > 0)
        {
            var likeExists = await dbContext.Interactions.AnyAsync(
                i => i.UserId == userId.Value && i.PostId == post.PostId && i.InteractionType == InteractionType.Like,
                cancellationToken);

            if (!likeExists)
            {
                dbContext.Interactions.Add(new Interaction
                {
                    UserId = userId.Value,
                    PostId = post.PostId,
                    InteractionType = InteractionType.Like,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var author = await dbContext.Users.AsNoTracking()
            .FirstAsync(u => u.Id == userId.Value, cancellationToken);

        return Ok(new
        {
            postId = post.PostId,
            tags,
            contentHtml = ContentFormatter.HighlightTags(post.Content),
            relativeTime = "just now",
            author = new
            {
                displayName = author.DisplayName,
                username = author.UserName,
                avatarUrl = author.AvatarUrl
            }
        });
    }

    [HttpPost("interactions/reribb")]
    public async Task<IActionResult> AddReribb([FromBody] ReribbRequest request, CancellationToken cancellationToken)
    {
        if (request.PostId <= 0)
        {
            return BadRequest(new { error = "Invalid post id." });
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var postExists = await dbContext.Posts.AnyAsync(x => x.PostId == request.PostId, cancellationToken);
        if (!postExists)
        {
            return NotFound(new { error = "Post not found." });
        }

        var alreadyExists = await dbContext.Interactions.AnyAsync(
            x => x.UserId == userId.Value && x.PostId == request.PostId && x.InteractionType == InteractionType.Reribb,
            cancellationToken);

        if (!alreadyExists)
        {
            dbContext.Interactions.Add(new Interaction
            {
                UserId = userId.Value,
                PostId = request.PostId,
                InteractionType = InteractionType.Reribb,
                CreatedAt = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var reribbsCount = await dbContext.Interactions.CountAsync(
            x => x.PostId == request.PostId && x.InteractionType == InteractionType.Reribb,
            cancellationToken);

        return Ok(new { postId = request.PostId, reribbsCount });
    }

    [HttpPost("interactions/answer")]
    public async Task<IActionResult> AddAnswer([FromBody] AnswerRequest request, CancellationToken cancellationToken)
    {
        if (request.PostId <= 0)
        {
            return BadRequest(new { error = "Invalid post id." });
        }

        var content = (request.Content ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            return BadRequest(new { error = "Answer content is required." });
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var post = await dbContext.Posts.AsNoTracking().FirstOrDefaultAsync(x => x.PostId == request.PostId, cancellationToken);
        if (post is null)
        {
            return NotFound(new { error = "Post not found." });
        }

        var interaction = await dbContext.Interactions.FirstOrDefaultAsync(
            x => x.UserId == userId.Value && x.PostId == request.PostId && x.InteractionType == InteractionType.Comment,
            cancellationToken);

        if (interaction is null)
        {
            interaction = new Interaction
            {
                UserId = userId.Value,
                PostId = request.PostId,
                InteractionType = InteractionType.Comment,
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Interactions.Add(interaction);
        }
        else
        {
            interaction.Content = content;
            interaction.CreatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var commentsCount = await dbContext.Interactions.CountAsync(
            x => x.PostId == request.PostId && x.InteractionType == InteractionType.Comment,
            cancellationToken);

        var user = await dbContext.Users.AsNoTracking().FirstAsync(x => x.Id == userId.Value, cancellationToken);

        return Ok(new
        {
            postId = request.PostId,
            commentsCount,
            answer = new
            {
                displayName = user.DisplayName,
                username = user.UserName,
                avatarUrl = user.AvatarUrl,
                content = interaction.Content,
                relativeTime = "just now"
            }
        });
    }

    private int? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(raw, out var userId))
        {
            return userId;
        }

        return null;
    }

    public class CreatePostRequest
    {
        public string? Content { get; set; }
        public int? ParentPostId { get; set; }
    }

    public class ReribbRequest
    {
        public int PostId { get; set; }
    }

    public class AnswerRequest
    {
        public int PostId { get; set; }
        public string? Content { get; set; }
    }
}

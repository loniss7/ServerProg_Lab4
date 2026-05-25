using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServerProg_Lab5.Models;
using ServerProg_Lab5.Services;

namespace ServerProg_Lab5.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();
        EnsureSchema(context);

        if (!context.Users.Any())
        {
            SeedInitialData(context);
        }

        EnsureIdentityFields(context);
        EnsurePostTags(context);
    }

    private static void EnsureSchema(AppDbContext context)
    {
        EnsureColumn(context, "users", "normalized_username", "TEXT");
        EnsureColumn(context, "users", "password_hash", "TEXT");
        EnsureColumn(context, "users", "security_stamp", "TEXT");
        EnsureColumn(context, "users", "concurrency_stamp", "TEXT");
        EnsureColumn(context, "users", "email", "TEXT");
        EnsureColumn(context, "users", "normalized_email", "TEXT");
        EnsureColumn(context, "users", "email_confirmed", "INTEGER NOT NULL DEFAULT 0");
        EnsureColumn(context, "users", "phone_number", "TEXT");
        EnsureColumn(context, "users", "phone_number_confirmed", "INTEGER NOT NULL DEFAULT 0");
        EnsureColumn(context, "users", "two_factor_enabled", "INTEGER NOT NULL DEFAULT 0");
        EnsureColumn(context, "users", "lockout_end", "TEXT");
        EnsureColumn(context, "users", "lockout_enabled", "INTEGER NOT NULL DEFAULT 0");
        EnsureColumn(context, "users", "access_failed_count", "INTEGER NOT NULL DEFAULT 0");

        context.Database.ExecuteSqlRaw("CREATE UNIQUE INDEX IF NOT EXISTS ix_users_normalized_username ON users(normalized_username)");

        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS tags (
                tag_id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL UNIQUE,
                created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            )");

        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS post_tags (
                post_id INTEGER NOT NULL,
                tag_id INTEGER NOT NULL,
                PRIMARY KEY (post_id, tag_id),
                FOREIGN KEY(post_id) REFERENCES posts(post_id) ON DELETE CASCADE,
                FOREIGN KEY(tag_id) REFERENCES tags(tag_id) ON DELETE CASCADE
            )");

        context.Database.ExecuteSqlRaw("CREATE INDEX IF NOT EXISTS idx_post_tags_post_id ON post_tags(post_id)");
        context.Database.ExecuteSqlRaw("CREATE INDEX IF NOT EXISTS idx_post_tags_tag_id ON post_tags(tag_id)");
    }

    private static void EnsureIdentityFields(AppDbContext context)
    {
        var passwordHasher = new PasswordHasher<User>();
        var users = context.Users.ToList();

        foreach (var user in users)
        {
            if (string.IsNullOrWhiteSpace(user.NormalizedUserName))
            {
                user.NormalizedUserName = user.UserName?.ToUpperInvariant();
            }

            if (string.IsNullOrWhiteSpace(user.SecurityStamp))
            {
                user.SecurityStamp = Guid.NewGuid().ToString("N");
            }

            if (string.IsNullOrWhiteSpace(user.ConcurrencyStamp))
            {
                user.ConcurrencyStamp = Guid.NewGuid().ToString("N");
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = passwordHasher.HashPassword(user, "Password123!");
            }
        }

        context.SaveChanges();
    }

    private static void SeedInitialData(AppDbContext context)
    {
        var users = new List<User>
        {
            new() { UserName = "frogger_vig", DisplayName = "Viggo The Frogger", AvatarUrl = "https://i.pravatar.cc/100?u=frogger_vig@pravatar.com", Bio = "Digital artist exploring campus and code.", CreatedAt = DateTime.UtcNow.AddDays(-20), IsActive = true },
            new() { UserName = "dorm23_frogs", DisplayName = "FroggyFriends", AvatarUrl = "https://i.pravatar.cc/100?u=dorm23_frogs@pravatar.com", Bio = "Dorm 23 study and events updates.", CreatedAt = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new() { UserName = "ptst_toad", DisplayName = "Princess Toadstool", AvatarUrl = "https://i.pravatar.cc/100?u=ptst_toad@pravatar.com", Bio = "Campus life and community posts.", CreatedAt = DateTime.UtcNow.AddDays(-40), IsActive = true },
            new() { UserName = "lostnfound", DisplayName = "SwampFinder", AvatarUrl = "https://i.pravatar.cc/100?u=swamp_finder@pravatar.com", Bio = "Lost and found channel.", CreatedAt = DateTime.UtcNow.AddDays(-10), IsActive = true }
        };

        context.Users.AddRange(users);
        context.SaveChanges();

        var posts = new List<Post>
        {
            new()
            {
                UserId = users[1].Id,
                Content = "Anyone want to form a study group for biology midterm? Meeting tomorrow at 3PM.",
                PostType = PostType.Text,
                CreatedAt = DateTime.UtcNow.AddMinutes(-25)
            },
            new()
            {
                UserId = users[0].Id,
                Content = "When the code compiles on the first try.",
                PostType = PostType.Video,
                MediaUrl = "/src/Standard_Mode_a_looed_gif_of_a_pixel_frog_flyi.mp4",
                MediaType = "video",
                ThumbnailUrl = "/src/istockphoto-831860650-1024x1024.jpg",
                AltText = "Pixel frog animation",
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new()
            {
                UserId = users[0].Id,
                Content = "Debugging sleep schedule. Send caffeine.",
                PostType = PostType.Image,
                MediaUrl = "/src/4x3_Photo_of_a_messy_desk_with_table.png",
                MediaType = "image",
                AltText = "Messy desk with coffee",
                CreatedAt = DateTime.UtcNow.AddHours(-8)
            },
            new()
            {
                UserId = users[2].Id,
                Content = "What is hopping, friends?",
                PostType = PostType.Text,
                CreatedAt = DateTime.UtcNow.AddHours(-11)
            },
            new()
            {
                UserId = users[3].Id,
                Content = "LOST: silver water bottle near Turtle Pond.",
                PostType = PostType.Text,
                CreatedAt = DateTime.UtcNow.AddMinutes(-45)
            },
            new()
            {
                UserId = users[1].Id,
                Content = "Campus Bonfire Night this Friday at 8PM. RSVP in comments.",
                PostType = PostType.Text,
                CreatedAt = DateTime.UtcNow.AddMinutes(-10)
            }
        };

        context.Posts.AddRange(posts);
        context.SaveChanges();

        context.Events.Add(new Event
        {
            PostId = posts[5].PostId,
            EventTime = DateTime.UtcNow.Date.AddDays(2).AddHours(20),
            Location = "South Quad",
            HostOrg = "Student Activities Board",
            RsvpCount = 63,
            MaxCapacity = 120
        });

        context.Interactions.AddRange(
            new Interaction { UserId = users[0].Id, PostId = posts[0].PostId, InteractionType = InteractionType.Comment, Content = "I am in", CreatedAt = DateTime.UtcNow.AddMinutes(-20) },
            new Interaction { UserId = users[2].Id, PostId = posts[0].PostId, InteractionType = InteractionType.Reribb, CreatedAt = DateTime.UtcNow.AddMinutes(-18) },
            new Interaction { UserId = users[3].Id, PostId = posts[0].PostId, InteractionType = InteractionType.Like, CreatedAt = DateTime.UtcNow.AddMinutes(-17) },
            new Interaction { UserId = users[1].Id, PostId = posts[1].PostId, InteractionType = InteractionType.Comment, Content = "Great edit", CreatedAt = DateTime.UtcNow.AddHours(-1) },
            new Interaction { UserId = users[2].Id, PostId = posts[1].PostId, InteractionType = InteractionType.Like, CreatedAt = DateTime.UtcNow.AddHours(-1) },
            new Interaction { UserId = users[3].Id, PostId = posts[1].PostId, InteractionType = InteractionType.Reribb, CreatedAt = DateTime.UtcNow.AddHours(-1) },
            new Interaction { UserId = users[0].Id, PostId = posts[2].PostId, InteractionType = InteractionType.Comment, Content = "Same", CreatedAt = DateTime.UtcNow.AddHours(-6) },
            new Interaction { UserId = users[1].Id, PostId = posts[5].PostId, InteractionType = InteractionType.Rsvp, CreatedAt = DateTime.UtcNow.AddMinutes(-5) },
            new Interaction { UserId = users[2].Id, PostId = posts[5].PostId, InteractionType = InteractionType.Rsvp, CreatedAt = DateTime.UtcNow.AddMinutes(-4) },
            new Interaction { UserId = users[3].Id, PostId = posts[5].PostId, InteractionType = InteractionType.Rsvp, CreatedAt = DateTime.UtcNow.AddMinutes(-3) }
        );

        context.SaveChanges();
    }

    private static void EnsurePostTags(AppDbContext context)
    {
        var posts = context.Posts.AsNoTracking()
            .Select(p => new { p.PostId, p.Content })
            .ToList();

        if (posts.Count == 0)
        {
            return;
        }

        var extractedPerPost = posts
            .Select(p => new { p.PostId, Tags = ContentFormatter.ExtractTags(p.Content).ToList() })
            .Where(x => x.Tags.Count > 0)
            .ToList();

        if (extractedPerPost.Count == 0)
        {
            return;
        }

        var allTagNames = extractedPerPost
            .SelectMany(x => x.Tags)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var tagsByName = context.Tags
            .Where(t => allTagNames.Contains(t.Name))
            .ToDictionary(t => t.Name, t => t, StringComparer.Ordinal);

        foreach (var tagName in allTagNames)
        {
            if (tagsByName.ContainsKey(tagName))
            {
                continue;
            }

            var tag = new Tag
            {
                Name = tagName,
                CreatedAt = DateTime.UtcNow
            };

            context.Tags.Add(tag);
            tagsByName[tagName] = tag;
        }

        context.SaveChanges();

        var postIds = extractedPerPost.Select(x => x.PostId).Distinct().ToList();

        var existingLinks = context.PostTags.AsNoTracking()
            .Where(pt => postIds.Contains(pt.PostId))
            .Select(pt => new { pt.PostId, pt.TagId })
            .ToList()
            .Select(x => (x.PostId, x.TagId))
            .ToHashSet();

        foreach (var post in extractedPerPost)
        {
            foreach (var tagName in post.Tags)
            {
                var tagId = tagsByName[tagName].TagId;
                if (existingLinks.Contains((post.PostId, tagId)))
                {
                    continue;
                }

                context.PostTags.Add(new PostTag
                {
                    PostId = post.PostId,
                    TagId = tagId
                });
            }
        }

        context.SaveChanges();
    }

    private static void EnsureColumn(AppDbContext context, string tableName, string columnName, string sqlType)
    {
        if (ColumnExists(context, tableName, columnName))
        {
            return;
        }

        context.Database.ExecuteSqlRaw($"ALTER TABLE {tableName} ADD COLUMN {columnName} {sqlType}");
    }

    private static bool ColumnExists(AppDbContext context, string tableName, string columnName)
    {
        using var connection = context.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            connection.Open();
        }

        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info({tableName})";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var existingColumnName = reader.GetString(1);
            if (string.Equals(existingColumnName, columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}

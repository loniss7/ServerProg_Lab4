using Microsoft.EntityFrameworkCore;
using ServerProg_Lab5.Models;

namespace ServerProg_Lab5.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<PostTag> PostTags => Set<PostTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("user_id");

            entity.Property(x => x.UserName).HasColumnName("username").IsRequired();
            entity.Property(x => x.NormalizedUserName).HasColumnName("normalized_username");
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash");
            entity.Property(x => x.SecurityStamp).HasColumnName("security_stamp");
            entity.Property(x => x.ConcurrencyStamp).HasColumnName("concurrency_stamp");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.NormalizedEmail).HasColumnName("normalized_email");
            entity.Property(x => x.EmailConfirmed).HasColumnName("email_confirmed").HasDefaultValue(false);
            entity.Property(x => x.PhoneNumber).HasColumnName("phone_number");
            entity.Property(x => x.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed").HasDefaultValue(false);
            entity.Property(x => x.TwoFactorEnabled).HasColumnName("two_factor_enabled").HasDefaultValue(false);
            entity.Property(x => x.LockoutEnd).HasColumnName("lockout_end");
            entity.Property(x => x.LockoutEnabled).HasColumnName("lockout_enabled").HasDefaultValue(false);
            entity.Property(x => x.AccessFailedCount).HasColumnName("access_failed_count").HasDefaultValue(0);

            entity.Property(x => x.DisplayName).HasColumnName("display_name").IsRequired();
            entity.Property(x => x.AvatarUrl).HasColumnName("avatar_url");
            entity.Property(x => x.Bio).HasColumnName("bio");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);

            entity.HasIndex(x => x.UserName).IsUnique();
            entity.HasIndex(x => x.NormalizedUserName).HasDatabaseName("ix_users_normalized_username").IsUnique();
            entity.ToTable(t => t.HasCheckConstraint("CK_users_is_active", "is_active IN (0, 1)"));
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.ToTable("posts");
            entity.HasKey(x => x.PostId);
            entity.Property(x => x.PostId).HasColumnName("post_id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.Content).HasColumnName("content").IsRequired();
            entity.Property(x => x.PostType)
                .HasColumnName("post_type")
                .HasConversion(
                    v => v.ToString().ToLowerInvariant(),
                    v => Enum.Parse<PostType>(v, true))
                .IsRequired();
            entity.Property(x => x.MediaUrl).HasColumnName("media_url");
            entity.Property(x => x.MediaType).HasColumnName("media_type");
            entity.Property(x => x.AltText).HasColumnName("alt_text");
            entity.Property(x => x.ThumbnailUrl).HasColumnName("thumbnail_url");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.ParentPostId).HasColumnName("parent_post_id");

            entity.HasOne(x => x.User)
                .WithMany(x => x.Posts)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ParentPost)
                .WithMany(x => x.Replies)
                .HasForeignKey(x => x.ParentPostId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(x => x.CreatedAt).HasDatabaseName("idx_posts_created");
            entity.HasIndex(x => x.PostType).HasDatabaseName("idx_posts_type");
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_posts_media_validation",
                "(post_type = 'text' AND media_url IS NULL) OR (post_type IN ('image', 'video') AND media_url IS NOT NULL)"));
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_posts_media_type",
                "media_type IS NULL OR media_type IN ('image', 'video')"));
        });

        modelBuilder.Entity<Interaction>(entity =>
        {
            entity.ToTable("interactions");
            entity.HasKey(x => x.InteractionId);
            entity.Property(x => x.InteractionId).HasColumnName("interaction_id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.PostId).HasColumnName("post_id");
            entity.Property(x => x.InteractionType)
                .HasColumnName("interaction_type")
                .HasConversion(
                    v => v.ToString().ToLowerInvariant(),
                    v => Enum.Parse<InteractionType>(v, true))
                .IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.Content).HasColumnName("content");

            entity.HasOne(x => x.User)
                .WithMany(x => x.Interactions)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Post)
                .WithMany(x => x.Interactions)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.PostId, x.InteractionType }).IsUnique();
            entity.HasIndex(x => x.InteractionType).HasDatabaseName("idx_interactions_type");
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_interactions_type",
                "interaction_type IN ('comment', 'reribb', 'like', 'rsvp')"));
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("events");
            entity.HasKey(x => x.EventId);
            entity.Property(x => x.EventId).HasColumnName("event_id");
            entity.Property(x => x.PostId).HasColumnName("post_id");
            entity.Property(x => x.EventTime).HasColumnName("event_time");
            entity.Property(x => x.Location).HasColumnName("location").IsRequired();
            entity.Property(x => x.HostOrg).HasColumnName("host_org");
            entity.Property(x => x.RsvpCount).HasColumnName("rsvp_count").HasDefaultValue(0);
            entity.Property(x => x.MaxCapacity).HasColumnName("max_capacity");

            entity.HasOne(x => x.Post)
                .WithOne(x => x.Event)
                .HasForeignKey<Event>(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.PostId).IsUnique();
            entity.HasIndex(x => x.EventTime).HasDatabaseName("idx_events_time");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tags");
            entity.HasKey(x => x.TagId);
            entity.Property(x => x.TagId).HasColumnName("tag_id");
            entity.Property(x => x.Name).HasColumnName("name").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<PostTag>(entity =>
        {
            entity.ToTable("post_tags");
            entity.HasKey(x => new { x.PostId, x.TagId });
            entity.Property(x => x.PostId).HasColumnName("post_id");
            entity.Property(x => x.TagId).HasColumnName("tag_id");

            entity.HasOne(x => x.Post)
                .WithMany(x => x.PostTags)
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Tag)
                .WithMany(x => x.PostTags)
                .HasForeignKey(x => x.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

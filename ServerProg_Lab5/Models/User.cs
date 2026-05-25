using Microsoft.AspNetCore.Identity;

namespace ServerProg_Lab5.Models;

public class User : IdentityUser<int>
{
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
}

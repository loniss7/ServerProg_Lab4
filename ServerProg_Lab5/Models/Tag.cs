namespace ServerProg_Lab5.Models;

public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}

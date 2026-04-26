using System.ComponentModel.DataAnnotations;

namespace ServerProg_Lab3.Models;

public sealed class EmailRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}

using System.ComponentModel.DataAnnotations;

namespace ServerProg_Lab5.ViewModels;

public class RegisterViewModel
{
    [Required]
    [StringLength(60, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

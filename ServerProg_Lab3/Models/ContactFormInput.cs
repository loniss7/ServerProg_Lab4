using System.ComponentModel.DataAnnotations;
using ServerProg_Lab3.Validation;

namespace ServerProg_Lab3.Models;

public sealed class ContactFormInput
{
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
    [EduEmail(ErrorMessage = "Please use an email on a .edu domain.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Topic is required.")]
    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    public string Message { get; set; } = string.Empty;
}

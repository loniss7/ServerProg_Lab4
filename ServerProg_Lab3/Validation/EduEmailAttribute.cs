using System.ComponentModel.DataAnnotations;

namespace ServerProg_Lab3.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EduEmailAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not string email || string.IsNullOrWhiteSpace(email))
        {
            return new ValidationResult(ErrorMessage ?? "Email must be a valid .edu address.");
        }

        int atIndex = email.LastIndexOf('@');
        if (atIndex < 0 || atIndex == email.Length - 1)
        {
            return new ValidationResult(ErrorMessage ?? "Email must be a valid .edu address.");
        }

        string host = email[(atIndex + 1)..].Trim();
        bool isEduDomain = host.EndsWith(".edu", StringComparison.OrdinalIgnoreCase);

        return isEduDomain
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage ?? "Email must be a valid .edu address.");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ServerProg_Lab3.Models;
using ServerProg_Lab3.Services;

namespace ServerProg_Lab3.Pages;

public class ContactModel : PageModel
{
    private readonly IContactSubmissionCsvService _contactSubmissionCsvService;
    private readonly ILogger<ContactModel> _logger;

    public ContactModel(
        IContactSubmissionCsvService contactSubmissionCsvService,
        ILogger<ContactModel> logger)
    {
        _contactSubmissionCsvService = contactSubmissionCsvService;
        _logger = logger;
    }

    [BindProperty]
    public ContactFormInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _contactSubmissionCsvService.SaveAsync(Input, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save contact submission to CSV for {Email}", Input.Email);
            ModelState.AddModelError(string.Empty, "Failed to save your message. Please try again.");
            return Page();
        }

        SuccessMessage = "Message sent! We'll hop to it.";
        return RedirectToPage();
    }
}

using System.ComponentModel.DataAnnotations;
using ServerProg_Lab3.Middleware;
using ServerProg_Lab3.Models;
using ServerProg_Lab3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.Configure<MailtrapSettings>(builder.Configuration.GetSection(MailtrapSettings.SectionName));
builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddSingleton<IContactSubmissionCsvService, ContactSubmissionCsvService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/404");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/404");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseRouting();

app.MapPost("/api/send-email", async (EmailRequest mailData, IMailService mailService) =>
{
    var validationContext = new ValidationContext(mailData);
    var validationResults = new List<ValidationResult>();

    bool isValid = Validator.TryValidateObject(mailData, validationContext, validationResults, validateAllProperties: true);
    if (!isValid)
    {
        return Results.BadRequest(new { error = "Please provide a valid email address." });
    }

    bool sent = await mailService.SendEmailAsync(
        mailData.Email,
        "You are awesome!",
        "Congrats for sending test email with Mailtrap!");

    return sent
        ? Results.Ok(new { message = "Email sent" })
        : Results.Json(new { error = "Could not send email" }, statusCode: StatusCodes.Status500InternalServerError);
});

app.MapRazorPages();

app.Run();

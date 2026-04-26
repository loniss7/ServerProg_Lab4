using Mailtrap.NET;
using Mailtrap.NET.Configuration;
using Mailtrap.NET.Contracts.Request;
using Mailtrap.NET.Contracts.Response;
using Microsoft.Extensions.Options;
using ServerProg_Lab3.Models;

namespace ServerProg_Lab3.Services;

public sealed class MailService : IMailService
{
    private readonly ILogger<MailService> _logger;
    private readonly MailtrapSettings _mailtrapSettings;

    public MailService(ILogger<MailService> logger, IOptions<MailtrapSettings> mailtrapOptions)
    {
        _logger = logger;
        _mailtrapSettings = mailtrapOptions.Value;
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        if (!IsConfigured())
        {
            _logger.LogError("Mailtrap settings are incomplete. Email to {ToEmail} was not sent.", toEmail);
            return false;
        }

        try
        {
            using var client = new MailtrapClient(
                new HttpClient(),
                new MailtrapApiConfiguration(new Uri(_mailtrapSettings.ApiBaseUrl), _mailtrapSettings.ApiToken));

            var mail = new EmailWithText(
                from: new EmailInfo(_mailtrapSettings.SenderEmail, _mailtrapSettings.SenderName),
                to: [new EmailInfo(toEmail, toEmail)],
                subject: subject,
                text: body,
                cc: null,
                bcc: null,
                attachments: null);

            MailtrapResponse response = await client.EmailSending.SendAsync(mail);
            bool success = response.Success;

            if (!success)
            {
                _logger.LogError("Mailtrap API returned unsuccessful response for {ToEmail}", toEmail);
                return false;
            }

            _logger.LogInformation("Email successfully sent to {ToEmail}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while sending email to {ToEmail}", toEmail);
            return false;
        }
    }

    private bool IsConfigured()
    {
        return !string.IsNullOrWhiteSpace(_mailtrapSettings.ApiToken)
               && !string.IsNullOrWhiteSpace(_mailtrapSettings.SenderEmail)
               && !string.IsNullOrWhiteSpace(_mailtrapSettings.SenderName)
               && !string.IsNullOrWhiteSpace(_mailtrapSettings.ApiBaseUrl);
    }
}

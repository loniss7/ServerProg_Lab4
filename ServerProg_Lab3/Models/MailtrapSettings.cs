namespace ServerProg_Lab3.Models;

public sealed class MailtrapSettings
{
    public const string SectionName = "MailtrapSettings";

    public string ApiToken { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = "https://send.api.mailtrap.io";
    public string SenderEmail { get; set; } = "hello@greenswamp.com";
    public string SenderName { get; set; } = "Mailtrap Test";
}

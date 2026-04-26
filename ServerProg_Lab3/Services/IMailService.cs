namespace ServerProg_Lab3.Services;

public interface IMailService
{
    Task<bool> SendEmailAsync(string toEmail, string subject, string body);
}

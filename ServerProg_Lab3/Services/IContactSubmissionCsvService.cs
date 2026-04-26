using ServerProg_Lab3.Models;

namespace ServerProg_Lab3.Services;

public interface IContactSubmissionCsvService
{
    Task SaveAsync(ContactFormInput input, CancellationToken cancellationToken = default);
}

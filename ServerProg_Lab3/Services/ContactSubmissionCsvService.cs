using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using ServerProg_Lab3.Models;

namespace ServerProg_Lab3.Services;

public sealed class ContactSubmissionCsvService : IContactSubmissionCsvService
{
    private static readonly SemaphoreSlim FileWriteLock = new(1, 1);

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ContactSubmissionCsvService> _logger;

    public ContactSubmissionCsvService(
        IWebHostEnvironment environment,
        ILogger<ContactSubmissionCsvService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task SaveAsync(ContactFormInput input, CancellationToken cancellationToken = default)
    {
        string directoryPath = Path.Combine(_environment.ContentRootPath, "App_Data");
        string filePath = Path.Combine(directoryPath, "contact-submissions.csv");

        Directory.CreateDirectory(directoryPath);

        await FileWriteLock.WaitAsync(cancellationToken);
        try
        {
            bool fileExists = File.Exists(filePath);
            var fileInfo = new FileInfo(filePath);
            bool writeHeader = !fileExists || fileInfo.Length == 0;

            await using var stream = new FileStream(
                filePath,
                FileMode.Append,
                FileAccess.Write,
                FileShare.Read);
            await using var writer = new StreamWriter(stream);
            await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = writeHeader
            });

            var record = new ContactSubmissionCsvRecord
            {
                SubmittedAtUtc = DateTime.UtcNow,
                Name = input.Name,
                Email = input.Email,
                Topic = input.Topic,
                Message = input.Message
            };

            await csv.WriteRecordsAsync([record], cancellationToken);

            _logger.LogInformation("Contact form submission saved to CSV: {FilePath}", filePath);
        }
        finally
        {
            FileWriteLock.Release();
        }
    }

    private sealed class ContactSubmissionCsvRecord
    {
        public DateTime SubmittedAtUtc { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}

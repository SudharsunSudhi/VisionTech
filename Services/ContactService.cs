using System.Text.Json;
using VisonTechs.Web.Models;

namespace VisonTechs.Web.Services;

/// <summary>
/// Stores contact enquiries as JSON lines in App_Data/messages.jsonl.
/// Replace with an EF Core / SQL Server implementation or an email sender when ready.
/// </summary>
public class ContactService : IContactService
{
    private static readonly SemaphoreSlim FileLock = new(1, 1);
    private readonly string _filePath;
    private readonly ILogger<ContactService> _logger;

    public ContactService(IWebHostEnvironment env, ILogger<ContactService> logger)
    {
        var dir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dir);
        _filePath = Path.Combine(dir, "messages.jsonl");
        _logger = logger;
    }

    public async Task SaveAsync(ContactMessage message)
    {
        message.SubmittedAtUtc = DateTime.UtcNow;
        var line = JsonSerializer.Serialize(message) + Environment.NewLine;

        await FileLock.WaitAsync();
        try
        {
            await File.AppendAllTextAsync(_filePath, line);
        }
        finally
        {
            FileLock.Release();
        }

        _logger.LogInformation("New contact enquiry received from {Email} for {Service}", message.Email, message.Service);
    }
}

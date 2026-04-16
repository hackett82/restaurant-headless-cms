using PFChangs.Core.Services;

namespace PFChangs.Infrastructure.Services;

/// <summary>
/// No-op email service. Registered when SmtpHost is not configured.
/// Silently drops all email sends.
/// </summary>
public class NullEmailService : IEmailService
{
    public Task SendAsync(string to, string subject, string htmlBody)
        => Task.CompletedTask;
}

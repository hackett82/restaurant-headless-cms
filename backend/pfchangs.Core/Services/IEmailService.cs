namespace PFChangs.Core.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody);
}

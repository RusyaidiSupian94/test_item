using Api.Data;
using Api.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace Api.Services;

public interface IEmailService
{
    Task<bool> IsConfiguredAsync();

    Task SendAsync(
        string toEmail,
        string toName,
        string subject,
        string htmlBody);
}

// EmailService mengambil host, port dan sender daripada table email_config.
// SMTP password kekal dalam environment variable Smtp__Password.
public sealed class EmailService : IEmailService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public EmailService(
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<bool> IsConfiguredAsync()
    {
        var configExists = await _db.EmailConfigs
            .AsNoTracking()
            .AnyAsync(config => config.IsActive);

        var password = _configuration["Smtp:Password"];
        return configExists && !string.IsNullOrWhiteSpace(password);
    }

    public async Task SendAsync(
        string toEmail,
        string toName,
        string subject,
        string htmlBody)
    {
        var settings = await _db.EmailConfigs
            .AsNoTracking()
            .SingleOrDefaultAsync(config => config.IsActive);

        if (settings is null)
        {
            throw new InvalidOperationException(
                "Tiada email_config aktif dalam database.");
        }

        var password = _configuration["Smtp:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Smtp__Password belum ditetapkan sebagai environment variable.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            settings.SenderName,
            settings.SenderEmail));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder
        {
            HtmlBody = htmlBody
        }.ToMessageBody();

        using var client = new SmtpClient();
        var security = settings.UseSsl
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(
            settings.SmtpServer,
            settings.SmtpPort,
            security);
        await client.AuthenticateAsync(
            settings.SmtpUsername,
            password);

        // MailKit 5 menyediakan SendAsync(MimeMessage) sebagai extension method.
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}

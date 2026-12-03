using System.Security.Cryptography;
using Api.Data;
using Api.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.DataProtection;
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

// EmailService mengambil config daripada table email_config.
// Password database stored dalam bentuk encrypted Data Protection.
public sealed class EmailService : IEmailService
{
    private readonly ApplicationDbContext _db;
    private readonly IDataProtector _passwordProtector;

    public EmailService(
        ApplicationDbContext db,
        IDataProtector passwordProtector)
    {
        _db = db;
        _passwordProtector = passwordProtector;
    }

    public async Task<bool> IsConfiguredAsync()
    {
        var settings = await _db.EmailConfigs
            .AsNoTracking()
            .SingleOrDefaultAsync(config => config.IsActive);

        if (settings is null ||
            string.IsNullOrWhiteSpace(settings.SmtpPasswordEncrypted))
        {
            return false;
        }

        try
        {
            return !string.IsNullOrWhiteSpace(
                _passwordProtector.Unprotect(settings.SmtpPasswordEncrypted));
        }
        catch (CryptographicException)
        {
            return false;
        }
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

        string password;
        try
        {
            password = _passwordProtector.Unprotect(
                settings.SmtpPasswordEncrypted);
        }
        catch (CryptographicException exception)
        {
            throw new InvalidOperationException(
                "Password SMTP tidak boleh di-decrypt. Data Protection key mungkin berubah.",
                exception);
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
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}

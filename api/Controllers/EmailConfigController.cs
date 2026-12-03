using Api.Data;
using Api.DTOs.Email;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

// Demo configuration endpoint.
// Production perlu tambah role Admin, bukan benarkan semua user login.
[ApiController]
[Route("api/email-config")]
[Authorize]
public sealed class EmailConfigController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IDataProtector _passwordProtector;

    public EmailConfigController(
        ApplicationDbContext db,
        IDataProtector passwordProtector)
    {
        _db = db;
        _passwordProtector = passwordProtector;
    }

    // GET /api/email-config
    // Password tidak pernah dipulangkan.
    [HttpGet]
    public async Task<ActionResult<EmailConfigResponse>> Get()
    {
        var config = await _db.EmailConfigs
            .AsNoTracking()
            .OrderByDescending(item => item.UpdatedAt)
            .FirstOrDefaultAsync();

        return config is null
            ? NotFound(new { message = "email_config belum dibuat." })
            : Ok(ToResponse(config));
    }

    // PUT /api/email-config
    // Password yang diterima akan di-encrypt sebelum masuk SQLite.
    [HttpPut]
    public async Task<ActionResult<EmailConfigResponse>> Upsert(
        EmailConfigRequest request)
    {
        var smtpServer = request.SmtpServer?.Trim();
        var username = request.SmtpUsername?.Trim();
        var senderEmail = request.SenderEmail?.Trim();
        var senderName = request.SenderName?.Trim();

        if (string.IsNullOrWhiteSpace(smtpServer) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(senderEmail) ||
            string.IsNullOrWhiteSpace(senderName))
        {
            return BadRequest(new
            {
                message = "SMTP server, username, sender email dan sender name wajib diisi."
            });
        }

        if (request.SmtpPort is not (465 or 587))
        {
            return BadRequest(new
            {
                message = "SMTP port untuk contoh ini ialah 465 atau 587."
            });
        }

        var config = await _db.EmailConfigs
            .OrderByDescending(item => item.UpdatedAt)
            .FirstOrDefaultAsync();

        if (config is null)
        {
            if (string.IsNullOrWhiteSpace(request.SmtpPassword))
            {
                return BadRequest(new
                {
                    message = "Password SMTP wajib diisi untuk config pertama."
                });
            }

            config = new EmailConfig();
            _db.EmailConfigs.Add(config);
        }

        config.SmtpServer = smtpServer;
        config.SmtpPort = request.SmtpPort;
        config.UseSsl = request.UseSsl;
        config.SmtpUsername = username;
        config.SenderName = senderName;
        config.SenderEmail = senderEmail;
        config.IsActive = request.IsActive;
        config.UpdatedAt = DateTime.UtcNow;

        // Password kosong bermaksud kekalkan encrypted password lama.
        if (!string.IsNullOrWhiteSpace(request.SmtpPassword))
        {
            config.SmtpPasswordEncrypted = _passwordProtector.Protect(
                request.SmtpPassword);
        }

        // Pastikan hanya satu config aktif.
        var otherConfigs = await _db.EmailConfigs
            .Where(item => item.Id != config.Id && item.IsActive)
            .ToListAsync();

        foreach (var otherConfig in otherConfigs)
        {
            otherConfig.IsActive = false;
        }

        await _db.SaveChangesAsync();
        return Ok(ToResponse(config));
    }

    private static EmailConfigResponse ToResponse(EmailConfig config) =>
        new(
            config.Id,
            config.SmtpServer,
            config.SmtpPort,
            config.UseSsl,
            config.SmtpUsername,
            config.SenderName,
            config.SenderEmail,
            config.IsActive,
            !string.IsNullOrWhiteSpace(config.SmtpPasswordEncrypted),
            config.UpdatedAt);
}

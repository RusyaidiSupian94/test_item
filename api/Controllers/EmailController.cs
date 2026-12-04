using System.Security.Claims;
using Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

// Endpoint test email untuk user yang sudah login.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class EmailController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        AuthService authService,
        IEmailService emailService,
        ILogger<EmailController> logger)
    {
        _authService = authService;
        _emailService = emailService;
        _logger = logger;
    }

    // POST /api/email/test
    // Email dihantar kepada email user yang sedang login.
    [HttpPost("test")]
    public async Task<IActionResult> SendTestEmail()
    {
        if (!await _emailService.IsConfiguredAsync())
        {
            return BadRequest(new
            {
                message = "email_config belum aktif atau Smtp__Password belum ditetapkan."
            });
        }

        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idValue, out var userId))
        {
            return Unauthorized();
        }

        var user = await _authService.GetUserAsync(userId);
        if (user is null)
        {
            return NotFound(new { message = "User tidak dijumpai." });
        }

        try
        {
            await _emailService.SendAsync(
                user.Email,
                user.Name,
                "Test email daripada Api",
                $"<h1>Hai {user.Name}</h1><p>SMTP Api berjaya menghantar email.</p>");

            return Ok(new { message = "Email berjaya dihantar." });
        }
        catch (Exception exception)
        {
            // Jangan pulangkan password SMTP kepada client.
            _logger.LogError(exception, "SMTP gagal menghantar test email.");
            return StatusCode(500, new
            {
                message = $"Email gagal dihantar. Semak log API dan konfigurasi SMTP.{exception.Message}"
            });
        }
    }
}

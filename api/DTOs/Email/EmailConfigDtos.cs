namespace Api.DTOs.Email;

// Password diterima sekali melalui HTTPS, kemudian di-encrypt sebelum disimpan.
public sealed class EmailConfigRequest
{
    public string? SmtpServer { get; set; }

    public int SmtpPort { get; set; } = 587;

    public bool UseSsl { get; set; }

    public string? SmtpUsername { get; set; }

    public string? SmtpPassword { get; set; }

    public string? SenderName { get; set; }

    public string? SenderEmail { get; set; }

    public bool IsActive { get; set; } = true;
}

// Response tidak memulangkan password encrypted.
public sealed record EmailConfigResponse(
    int Id,
    string SmtpServer,
    int SmtpPort,
    bool UseSsl,
    string SmtpUsername,
    string SenderName,
    string SenderEmail,
    bool IsActive,
    bool HasPassword,
    DateTime UpdatedAt);

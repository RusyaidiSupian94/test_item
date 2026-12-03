using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models;

// Configuration SMTP yang boleh berubah tanpa rebuild aplikasi.
// Password SMTP sengaja tidak disimpan dalam table.
[Table("email_config")]
public sealed class EmailConfig
{
    [Key]
    public int Id { get; set; }

    [MaxLength(255)]
    public string SmtpServer { get; set; } = string.Empty;

    public int SmtpPort { get; set; } = 587;

    public bool UseSsl { get; set; }

    [MaxLength(255)]
    public string SmtpUsername { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SenderName { get; set; } = "Api";

    [MaxLength(255)]
    public string SenderEmail { get; set; } = string.Empty;
    
    [MaxLength(2000)]
    public string SmtpPasswordEncrypted { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime UpdatedAt { get; set; }
}
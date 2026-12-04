using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

// Semua maklumat profile disimpan dalam table profiles.
// UserId ialah foreign key kepada Users.Id.
[Table("Profiles")]
[Index(nameof(UserId), IsUnique = true)]
public sealed class Profile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    // Email profile diselaraskan dengan Users.Email apabila profile diubah.
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(200)]
    public string? Address1 { get; set; }

    [MaxLength(200)]
    public string? Address2 { get; set; }

    [MaxLength(200)]
    public string? Address3 { get; set; }

    [MaxLength(20)]
    public string? Postcode { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

// Table Users menyimpan identiti dan login user.
// Maklumat profile tambahan berada dalam table profiles.
[Table("Users")]
[Index(nameof(Email), IsUnique = true)]
public class ApplicationUser
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    // Simpan hash password, bukan password asal.
    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // One-to-one relationship: Users.Id = Profile.UserId.
    public Profile? Profile { get; set; }
}

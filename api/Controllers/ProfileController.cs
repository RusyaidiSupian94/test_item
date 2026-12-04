using System.Security.Claims;
using Api.Data;
using Api.DTOs.Profile;
using Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

// Profile user semasa.
[ApiController]
[Route("api/profile")]
[Authorize]
public sealed class ProfileController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ProfileController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/profile
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> GetProfile()
    {
        var result = await GetCurrentProfileAsync();
        if (result is null)
        {
            return NotFound(new { message = "User tidak dijumpai." });
        }

        return Ok(ProfileResponse.From(
            result.Value.User,
            result.Value.Profile));
    }

    // PUT /api/profile
    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> UpdateProfile(
        UpdateProfileRequest request)
    {
        var result = await GetCurrentProfileAsync();
        if (result is null)
        {
            return NotFound(new { message = "User tidak dijumpai." });
        }

        var user = result.Value.User;
        var profile = result.Value.Profile;
        var name = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        {
            return BadRequest(new
            {
                message = "Nama wajib diisi dan maksimum 100 aksara."
            });
        }

        if (request.DateOfBirth.HasValue &&
            request.DateOfBirth.Value.Date > DateTime.UtcNow.Date)
        {
            return BadRequest(new
            {
                message = "Tarikh lahir tidak boleh berada pada masa hadapan."
            });
        }

        // Email ialah read-only dalam profile. Ia disalin daripada Users.Email.
        user.Name = name;
        profile.Email = user.Email;
        profile.DateOfBirth = request.DateOfBirth?.Date;
        profile.Address1 = Clean(request.Address1, 200);
        profile.Address2 = Clean(request.Address2, 200);
        profile.Address3 = Clean(request.Address3, 200);
        profile.Postcode = Clean(request.Postcode, 20);
        profile.City = Clean(request.City, 100);
        profile.State = Clean(request.State, 100);
        profile.Country = Clean(request.Country, 100);

        await _db.SaveChangesAsync();
        return Ok(ProfileResponse.From(user, profile));
    }

    private async Task<(ApplicationUser User, Profile Profile)?>
        GetCurrentProfileAsync()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idValue, out var userId))
        {
            return null;
        }

        var user = await _db.Users
            .SingleOrDefaultAsync(item => item.Id == userId);

        if (user is null)
        {
            return null;
        }

        var profile = await _db.Profiles
            .SingleOrDefaultAsync(item => item.UserId == user.Id);

        // User lama mungkin belum mempunyai row profile.
        // Cipta row kosong secara automatik supaya GET profile terus berfungsi.
        if (profile is null)
        {
            profile = new Profile
            {
                UserId = user.Id,
                Email = user.Email
            };

            _db.Profiles.Add(profile);
            await _db.SaveChangesAsync();
        }

        return (user, profile);
    }

    private static string? Clean(string? value, int maxLength)
    {
        var cleaned = value?.Trim();
        return string.IsNullOrWhiteSpace(cleaned)
            ? null
            : cleaned![..Math.Min(cleaned.Length, maxLength)];
    }
}

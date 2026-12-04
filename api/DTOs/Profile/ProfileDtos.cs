using Api.Models;
using ProfileEntity = Api.Models.Profile;

namespace Api.DTOs.Profile;

// Data profile yang dipulangkan kepada Flutter.
public sealed record ProfileResponse(
    int Id,
    string Name,
    string Email,
    DateTime CreatedAt,
    DateTime? DateOfBirth,
    string? Address1,
    string? Address2,
    string? Address3,
    string? Postcode,
    string? City,
    string? State,
    string? Country)
{
    public static ProfileResponse From(
        ApplicationUser user,
        ProfileEntity profile) =>
        new(
            user.Id,
            user.Name,
            profile.Email,
            user.CreatedAt,
            profile.DateOfBirth,
            profile.Address1,
            profile.Address2,
            profile.Address3,
            profile.Postcode,
            profile.City,
            profile.State,
            profile.Country);
}

// Body untuk PUT /api/profile.
public sealed class UpdateProfileRequest
{
    public string? Name { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Postcode { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }
}

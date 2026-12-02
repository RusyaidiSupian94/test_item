using Api.Models;
namespace Api.DTOs.Auth;

// Data refresh token yang selamat dipaparkan dalam dashboard.
// TokenHash sengaja tidak dihantar kepada frontend.
public sealed record TokenResponse(
    int Id,
    int UserId,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    DateTime? RevokedAt)
{
    public static TokenResponse From(RefreshToken token) =>
        new(token.Id, token.UserId, token.CreatedAt, token.ExpiresAt, token.RevokedAt);
}

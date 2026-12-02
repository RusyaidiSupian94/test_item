using Api.Data;
using Api.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

// Route asas ialah /api/token.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class TokenController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    
    public TokenController(ApplicationDbContext db)
    {
        _db = db;
    }

    //api/token
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TokenResponse>>> GetTokens(){
        var tokens = await _db.RefreshTokens
            .AsNoTracking()
            .OrderByDescending(token => token.CreatedAt)
            .Select(token => new TokenResponse(
                token.Id,
                token.UserId,
                token.CreatedAt,
                token.ExpiresAt,
                token.RevokedAt))
            .ToListAsync();

        return Ok(tokens);
    }

}

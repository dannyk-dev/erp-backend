using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Auth;
using saas_starter_dotnet.Application.Flags;
using saas_starter_dotnet.Application.Services;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;
using saas_starter_dotnet.Infrastructure.Middleware;

namespace saas_starter_dotnet.Controllers;

using static OrgResolutionMiddleware;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth, JwtTokenService jwt, AppDbContext db) : ControllerBase
{

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req, [FromQuery] OnboardingOptions onboardingOptions, CancellationToken ct)
    {
        var user = await auth.RegisterAsync(req, onboardingOptions, ct);
        if (user is null) return UnprocessableEntity();

        var token = jwt.CreateAccessToken(user);
        return Ok(new AuthResponse
        {
            AccessToken = token
        });
    }
    
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var user = await auth.LoginAsync(req.Email, req.Password, ct);
        if (user is null) return Unauthorized();
        var token = jwt.CreateAccessToken(user);
        return Ok(new AuthResponse { AccessToken = token });
    }
    [HttpPost("google")]
    public async Task<ActionResult<AuthResponse>> Google([FromBody] ExternalLoginRequest req, CancellationToken ct)
    {
        var user = await auth.LoginWithGoogleAsync(req.IdToken, ct);
        var token = jwt.CreateAccessToken(user);
        return Ok(new AuthResponse { AccessToken = token });
    }
    [HttpPost("apple")]
    public async Task<ActionResult<AuthResponse>> Apple([FromBody] ExternalLoginRequest req, CancellationToken ct)
    {
        var user = await auth.LoginWithAppleAsync(req.IdToken, ct);
        var token = jwt.CreateAccessToken(user);
        return Ok(new AuthResponse { AccessToken = token });
    }
    
    [HttpGet("me")]
    public async Task<ActionResult<object>> Me(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var user = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.Id, u.Email, u.Name, u.Permissions, u.ActiveOrganizationId })
            .FirstOrDefaultAsync(ct);

        if (user is null) return NotFound();

        var orgs = await db.UserOrganizations.AsNoTracking()
            .Where(uo => uo.UserId == userId)
            .Select(uo => new
            {
                uo.Organization.Id,
                uo.Organization.Name,
                uo.Role
            })
            .OrderBy(o => o.Name)
            .ToListAsync(ct);

        var active = orgs.FirstOrDefault(o => o.Id == user.ActiveOrganizationId);

        return Ok(new
        {
            user.Id,
            user.Email,
            user.Name,
            Permissions = (int)user.Permissions,
            ActiveOrganization = active, // { Id, Name } or null
            Organizations = orgs.Select(o => new { o.Id, o.Name, o.Role, IsActive = active is not null && o.Id == active.Id })
        });
    }
    
    public sealed record SwitchOrgRequest(Guid OrganizationId);

    [HttpPost("switch-org")]
    public async Task<IActionResult> SwitchOrg([FromBody] SwitchOrgRequest? body, CancellationToken ct)
    {
        if (body is null || body.OrganizationId == Guid.Empty)
            return BadRequest("organizationId required");

        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        // membership check
        var isMember = await db.UserOrganizations
            .AsNoTracking()
            .AnyAsync(uo => uo.UserId == userId && uo.OrganizationId == body.OrganizationId, ct);

        if (!isMember) return Forbid();

        // persist selection
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return NotFound();

        user.ActiveOrganizationId = body.OrganizationId;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Concurrency conflict. Retry.");
        }

        Response.Cookies.Append(
            CookieName,
            body.OrganizationId.ToString(),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(90),
                IsEssential = true
            });

        return NoContent();
    }
}

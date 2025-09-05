using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Auth;
using saas_starter_dotnet.Application.Flags;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Services;

public class AuthService(AppDbContext db, OrganizationService orgService) : IAuthService
{
    public async Task<User?> RegisterAsync(RegisterRequest request, OnboardingOptions onboarding, CancellationToken ct = default)
    {
        var emailNorm = request.Email.Trim().ToLowerInvariant();
        var exists = await db.Users.AnyAsync(u => u.Email.ToLower() == emailNorm, ct);
        if (exists) throw new InvalidOperationException("Email already registered.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = emailNorm,
            Name = request.FirstName + " " + request.LastName,
        };
        
        user.SetPassword(request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        if (!onboarding.CreateDefaultOrganizationOnSignup) return user;
        
        var orgName = $"{onboarding.DefaultOrgNamePrefix} {request.FirstName}'s Org".Trim();
        await orgService.OnboardAsync(orgName, user, ct);
        
        return user;
    }
    
    public async Task<User?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null) return null;
        if (!user.VerifyPassword(password)) return null;
        
        return user;
    }
    public async Task<User> LoginWithGoogleAsync(string idToken, CancellationToken ct = default)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);
        var email = payload.Email;
        var name = payload.Name ?? payload.Email;
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null) { user = new User { Email = email, Name = name }; db.Users.Add(user); await db.SaveChangesAsync(ct); }
        return user;
    }
    public async Task<User> LoginWithAppleAsync(string idToken, CancellationToken ct = default)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(idToken);
        var kid = jwt.Header.Kid;
        var http = new HttpClient();
        var jwksJson = await http.GetStringAsync("https://appleid.apple.com/auth/keys", ct);
        using var doc = JsonDocument.Parse(jwksJson);
        var keys = doc.RootElement.GetProperty("keys").EnumerateArray();
        SecurityKey? key = null;
        foreach (var k in keys)
        {
            if (k.GetProperty("kid").GetString() == kid)
            {
                var n = k.GetProperty("n").GetString();
                var e = k.GetProperty("e").GetString();
                key = new RsaSecurityKey(new System.Security.Cryptography.RSAParameters
                { Modulus = Base64UrlEncoder.DecodeBytes(n), Exponent = Base64UrlEncoder.DecodeBytes(e) });
                break;
            }
        }
        if (key is null) throw new SecurityTokenException("Apple key not found");
        var tvp = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = "https://appleid.apple.com", ValidateAudience = false, ValidateIssuerSigningKey = true, IssuerSigningKey = key, ValidateLifetime = true, ClockSkew = TimeSpan.FromMinutes(5) };
        handler.ValidateToken(idToken, tvp, out var _);
        var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? throw new Exception("Email missing");
        var name = email.Split('@')[0];
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null) { user = new User { Email = email, Name = name }; db.Users.Add(user); await db.SaveChangesAsync(ct); }
        return user;
    }
}

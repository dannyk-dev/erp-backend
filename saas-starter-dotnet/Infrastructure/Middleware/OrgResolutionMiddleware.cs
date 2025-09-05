using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Organizations; // IOrgContext

namespace saas_starter_dotnet.Infrastructure.Middleware;

public sealed class OrgResolutionMiddleware
{
    public const string CookieName = "active_org";
    public const string HeaderName = "X-Org-Id";

    private readonly RequestDelegate _next;
    public OrgResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(
        HttpContext http,
        AppDbContext db,
        IMemoryCache cache,
        IOrgContext ctx)               // ensure this interface exposes setters or a Set(...) method
    {
        if (http.User?.Identity?.IsAuthenticated == true &&
            Guid.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            // cache memberships for this user
            var memberships = await cache.GetOrCreateAsync($"org-memberships:{userId}", async e =>
            {
                e.SlidingExpiration = TimeSpan.FromMinutes(5);
                var ids = await db.UserOrganizations
                    .AsNoTracking()
                    .Where(uo => uo.UserId == userId)
                    .Select(uo => uo.OrganizationId)
                    .ToListAsync(http.RequestAborted);
                return ids.ToHashSet();
            }) as HashSet<Guid> ?? new HashSet<Guid>();

            Guid? chosen = null;

            if (http.Request.Headers.TryGetValue(HeaderName, out var hv) &&
                Guid.TryParse(hv.ToString(), out var hOrg) &&
                memberships.Contains(hOrg))
            {
                chosen = hOrg;
            }
            else if (http.Request.Cookies.TryGetValue(CookieName, out var cv) &&
                     Guid.TryParse(cv, out var cOrg) &&
                     memberships.Contains(cOrg))
            {
                chosen = cOrg;
            }
            else
            {
                var persisted = await db.Users
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => u.ActiveOrganizationId) // Guid?
                    .FirstOrDefaultAsync(http.RequestAborted);

                if (persisted is Guid p && memberships.Contains(p))
                    chosen = p;
            }

            if (chosen is Guid orgId)
            {
                var org = await db.Organizations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == orgId, http.RequestAborted);

                if (org is not null)
                {
                    ((OrgContext)ctx).OrganizationId = org.Id;
                    ((OrgContext)ctx).Organization = org;
                }
            }
        }

        await _next(http);
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Organizations;
using saas_starter_dotnet.Infrastructure.Data;

namespace saas_starter_dotnet.Infrastructure.Policy;

public sealed class OrganizationRoleHandler : AuthorizationHandler<OrganizationRoleRequirement>
{
    private readonly AppDbContext _db;
    private readonly IOrgContext _org;

    public OrganizationRoleHandler(AppDbContext db, IOrgContext org)
    {
        _db = db; _org = org;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrganizationRoleRequirement requirement)
    {
        if (_org.OrganizationId is not Guid orgId) return;

        var userIdStr = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId)) return;

        var hasRole = await _db.UserOrganizations
            .AsNoTracking()
            .AnyAsync(uo => uo.UserId == userId
                            && uo.OrganizationId == orgId
                            && uo.Role >= requirement.Minimum);

        if (hasRole) context.Succeed(requirement);
    }
}
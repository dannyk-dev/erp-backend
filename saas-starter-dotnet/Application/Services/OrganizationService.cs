using System.Linq.Expressions;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Organizations;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Services;
public class OrganizationService(AppDbContext db, ILogger<OrganizationService> logger, ICurrentUser currentUser)
    : BaseService<Organization>(db, logger, currentUser)
{
    public Task<PagedResult<Organization>> SearchAsync(string? name, string? sortBy, bool desc, PagingParams paging, CancellationToken ct = default)
    {
        Expression<Func<Organization, bool>>? where = null;
        if (!string.IsNullOrWhiteSpace(name)) where = o => o.Name.Contains(name);
        return ListAsync(where, sortBy, desc, paging, asNoTracking: true, ct: ct);
    }
    
    public async Task<Organization> OnboardAsync(string name, User owner, CancellationToken ct = default)
    {
        var org = new Organization { Name = name };
        await AddAsync(org, ct);
        
        Db.UserOrganizations.Add(new UserOrganization { OrganizationId = org.Id, UserId = owner.Id, Role = OrgRole.Admin });
        var user = Db.Users.First(x => x.Id == owner.Id);

        user.ActiveOrganizationId = org.Id;
        
        await Db.SaveChangesAsync(ct);
        return org;
    }

    public async Task<Organization> CreateOrganizationForUserAsync(
        OrganizationCreateRequest orgData,
        CancellationToken ct = default)
    {
        var me = await GetAppUser(ct);
        if (me is null) throw new UnauthorizedAccessException("User not found");

        var org = new Organization
        {
            Id = Guid.NewGuid(),
            Name = orgData.Name,
            ExternalId = orgData.ExternalId
        };
        await Db.Organizations.AddAsync(org, ct);

        var membership = new UserOrganization
        {
            UserId = me.Id,
            OrganizationId = org.Id,
            Role = OrgRole.Admin
        };
        await Db.UserOrganizations.AddAsync(membership, ct);

        me.ActiveOrganizationId = org.Id;

        await Db.SaveChangesAsync(ct);

        return org;
    }
}

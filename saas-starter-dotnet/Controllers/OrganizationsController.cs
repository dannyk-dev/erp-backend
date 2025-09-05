using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Application.DTOs.Organizations;
using saas_starter_dotnet.Application.Services;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Controllers;

[ApiController]
[Route("api/organizations")]
[Authorize]
public class OrganizationsController(OrganizationService service, AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrganizationResponse>>> List([FromQuery] OrganizationFilterRequest f, CancellationToken ct)
    {
        var paging = new PagingParams(f.Page, Math.Clamp(f.PageSize, 1, 100));
        var desc   = string.Equals(f.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var result = await service.SearchAsync(f.Name, f.SortBy, desc, paging, ct);
        return Ok(new PagedResult<OrganizationResponse>(result.Items.Select(OrganizationResponse.From).ToList(), result.Total, result.Page, result.PageSize));
    }
    
    [HttpPost("new")]
    public async Task<ActionResult<OrganizationResponse>> Create([FromBody] OrganizationCreateRequest req, CancellationToken ct)
    {
        Organization organization = new()
        {
            Name = req.Name,
            ExternalId = req.ExternalId
        };
        
        var org = await service.AddAsync(organization, ct);
        return Ok(OrganizationResponse.From(org));
    }

    [HttpPost]
    public async Task<ActionResult<OrganizationResponse>> CreateForUser([FromBody] OrganizationCreateRequest req, CancellationToken ct)
    {
        var org = await service.CreateOrganizationForUserAsync(req, ct);
        
        return Ok(OrganizationResponse.From(org));
    }
    
    [Authorize(Policy = "OrgAdmin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<OrganizationResponse>> Update(Guid id, [FromBody] OrganizationUpdateRequest req, CancellationToken ct)
    {
        var org = await service.GetByIdAsync(id, asNoTracking: false, ct: ct);
        if (org is null) return NotFound();
        
        if (!string.IsNullOrWhiteSpace(req.Name)) org.Name = req.Name;
        if (!string.IsNullOrWhiteSpace(req.ExternalId)) org.ExternalId = req.ExternalId;
        
        var updated = await service.UpdateAsync(org, ct);
        return Ok(OrganizationResponse.From(updated));
    }
    
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await service.SoftDeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
    
    [HttpPost("onboard")]
    public async Task<ActionResult<OrganizationResponse>> Onboard([FromBody] OnboardRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdStr is null) return Unauthorized();
        var userId = Guid.Parse(userIdStr);
        var user = await db.Users.FindAsync([userId], ct);
        if (user is null) return Unauthorized();
        
        var org = await service.OnboardAsync(req.OrganizationName, user, ct);
        
        return Ok(OrganizationResponse.From(org));
    }
}

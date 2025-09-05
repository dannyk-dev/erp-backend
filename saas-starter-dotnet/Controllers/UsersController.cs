using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Application.DTOs.Users;
using saas_starter_dotnet.Application.Services;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(UserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<UserResponse>>> List([FromQuery] UserFilterRequest f, CancellationToken ct)
    {
        var paging = new PagingParams(f.Page, Math.Clamp(f.PageSize, 1, 100));
        var desc   = string.Equals(f.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var result = await service.SearchAsync(f.Email, f.Name, f.SortBy, desc, paging, ct);
        
        return Ok(new PagedResult<UserResponse>(result.Items.Select(UserResponse.From).ToList(), result.Total, result.Page, result.PageSize));
    }
    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create([FromBody] UserCreateRequest req, CancellationToken ct)
    {
        var u = new User { Email = req.Email, Name = req.Name };
        if (!string.IsNullOrWhiteSpace(req.Password)) u.SetPassword(req.Password!);
        var created = await service.AddAsync(u, ct);
        return Ok(UserResponse.From(created));
    }
    [Authorize(Policy = "AdminOnly")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserResponse>> Update(Guid id, [FromBody] UserUpdateRequest req, CancellationToken ct)
    {
        var entity = await service.GetByIdAsync(id, asNoTracking: false, ct: ct);
        if (entity is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(req.Name)) entity.Name = req.Name;
        // if (!string.IsNullOrWhiteSpace(req.Role) && Enum.TryParse<UserRole>(req.Role, true, out var r)) entity.Role = r;
        if (!string.IsNullOrWhiteSpace(req.Password)) entity.SetPassword(req.Password);
        var updated = await service.UpdateAsync(entity, ct);
        return Ok(UserResponse.From(updated));
    }
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await service.SoftDeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}

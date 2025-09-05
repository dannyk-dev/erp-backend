using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Services;
public class UserService : BaseService<User>
{
    public UserService(AppDbContext db, ILogger<UserService> logger, ICurrentUser currentUser) : base(db, logger, currentUser) { }
    public Task<PagedResult<User>> SearchAsync(string? email, string? name, string? sortBy, bool desc, PagingParams paging, CancellationToken ct = default)
    {
        Expression<Func<User, bool>>? where = null;
        if (!string.IsNullOrWhiteSpace(email) || !string.IsNullOrWhiteSpace(name))
        {
            where = u => (email == null || u.Email.Contains(email)) && (name == null || u.Name.Contains(name));
        }
        return ListAsync(where, sortBy, desc, paging, asNoTracking: true, ct: ct);
    }
    public async Task<bool> SetPasswordAsync(Guid id, string password, CancellationToken ct = default)
    {
        var user = await Db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (user is null) return false;
        user.SetPassword(password);
        await Db.SaveChangesAsync(ct);
        return true;
    }
}

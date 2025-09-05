using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Infrastructure.Data;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Services;

public abstract class BaseService<TEntity> : ICrudService<TEntity> where TEntity : Entity
{
    protected readonly AppDbContext Db;
    protected readonly ILogger Logger;
    protected readonly DbSet<TEntity> Set;
    private readonly ICurrentUser _currentUser;


    protected BaseService(AppDbContext db, ILogger logger, ICurrentUser currentUser)
    {
        Db = db; Logger = logger; 
        Set = Db.Set<TEntity>();
        _currentUser = currentUser;
    }

    public virtual async Task<User?> GetAppUser(CancellationToken ct = default)
    {
        if (_currentUser.UserId is not { } userId) return null;
        
        return await Db.Users
            .Include(u => u.UserOrganizations)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
    }
    
    public virtual async Task<TEntity?> GetByIdAsync(Guid id, bool asNoTracking = true, CancellationToken ct = default)
    {
        var q = asNoTracking ? Set.AsNoTracking() : Set.AsQueryable();
        return await q.FirstOrDefaultAsync(e => e.Id == id, ct);
    }
    public virtual async Task<PagedResult<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate, string? sortBy, bool sortDesc, PagingParams paging, bool asNoTracking = true, CancellationToken ct = default)
    {
        IQueryable<TEntity> q = asNoTracking ? Set.AsNoTracking() : Set;
        if (predicate is not null) q = q.Where(predicate);
        var total = await q.CountAsync(ct);
        if (!string.IsNullOrWhiteSpace(sortBy)) q = ApplyOrderBy(q, sortBy!, sortDesc);
        q = q.Skip(paging.Skip).Take(paging.PageSize);
        var items = await q.ToListAsync(ct);
        return new PagedResult<TEntity>(items, total, paging.Page, paging.PageSize);
    }
    private static IQueryable<TEntity> ApplyOrderBy(IQueryable<TEntity> source, string propName, bool desc)
    {
        var prop = typeof(TEntity).GetProperty(propName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
        if (prop == null) return source;
        var param = Expression.Parameter(typeof(TEntity), "x");
        var body  = Expression.Property(param, prop);
        var keySelector = Expression.Lambda(body, param);
        var method = desc ? "OrderByDescending" : "OrderBy";
        var types = new Type[] { typeof(TEntity), prop.PropertyType };
        var mce = Expression.Call(typeof(Queryable), method, types, source.Expression, keySelector);
        return source.Provider.CreateQuery<TEntity>(mce);
    }
    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default) { await Set.AddAsync(entity, ct); await Db.SaveChangesAsync(ct); return entity; }
    public virtual async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default) { Set.Update(entity); await Db.SaveChangesAsync(ct); return entity; }
    public virtual async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default) { var entity = await Set.FirstOrDefaultAsync(x => x.Id == id, ct); if (entity is null) return false; entity.DeletedUtc = DateTime.UtcNow; await Db.SaveChangesAsync(ct); return true; }
}

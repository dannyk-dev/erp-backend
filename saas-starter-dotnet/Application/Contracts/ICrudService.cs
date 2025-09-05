using System.Linq.Expressions;
using saas_starter_dotnet.Application.Common;
using saas_starter_dotnet.Infrastructure.Entities;

namespace  saas_starter_dotnet.Application.Contracts;

public interface ICrudService<TEntity> where TEntity : Entity
{
    Task<TEntity?> GetByIdAsync(Guid id, bool asNoTracking = true, CancellationToken ct = default);
    Task<PagedResult<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate, string? sortBy, bool sortDesc, PagingParams paging, bool asNoTracking = true, CancellationToken ct = default);
    Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default);
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default);
    Task<bool>    SoftDeleteAsync(Guid id, CancellationToken ct = default);
}

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Tawzeef.Domain.Common;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Infrastructure.Persistence.Repositories;

public class BaseRepository<T>(AppDbContext context) : IBaseRepository<T> where T : class
{
    protected readonly DbSet<T> Set = context.Set<T>();

    private static IQueryable<T> ApplyIncludes(IQueryable<T> query, string[]? includes) =>
        includes is null ? query : includes.Aggregate(query, (q, include) => q.Include(include));

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await Set.FindAsync([id], ct);

    public async Task<T?> FindAsync(Expression<Func<T, bool>> predicate, string[]? includes = null, CancellationToken ct = default) =>
        await ApplyIncludes(Set.AsQueryable(), includes).FirstOrDefaultAsync(predicate, ct);

    public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, string[]? includes = null, CancellationToken ct = default)
    {
        var query = ApplyIncludes(Set.AsQueryable(), includes);
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(ct);
    }

    public async Task<PagedResult<T>> PageAsync(
        int pageIndex, int pageSize, Expression<Func<T, bool>>? predicate = null, string[]? includes = null,
        Expression<Func<T, object>>? orderBy = null, bool descending = false, CancellationToken ct = default)
    {
        var query = ApplyIncludes(Set.AsQueryable(), includes);
        if (predicate is not null) query = query.Where(predicate);
        query = ApplyStableOrder(query, orderBy, descending);

        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T> { Items = items, PageIndex = pageIndex, PageSize = pageSize, TotalCount = totalCount };
    }

    /// <summary>Confirmed 2026-12-03: Skip/Take over an unordered (or tie-heavy) query lets SQL
    /// Server return rows in any order per request, so an item could repeat on page 2 or vanish
    /// between pages (complaints queue, among others). Every page is now fully deterministic: the
    /// caller's order (or newest-first by CreationDate when none is given), then Id as tie-breaker.</summary>
    private IQueryable<T> ApplyStableOrder(IQueryable<T> query, Expression<Func<T, object>>? orderBy, bool descending)
    {
        var entityType = context.Model.FindEntityType(typeof(T));
        var hasId = entityType?.FindProperty("Id")?.ClrType == typeof(Guid);
        var hasCreationDate = entityType?.FindProperty("CreationDate")?.ClrType == typeof(DateTime);

        IOrderedQueryable<T>? ordered = null;
        if (orderBy is not null)
            ordered = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
        else if (hasCreationDate)
            ordered = query.OrderByDescending(e => EF.Property<DateTime>(e, "CreationDate"));

        if (!hasId) return ordered ?? query;
        return ordered is null
            ? query.OrderBy(e => EF.Property<Guid>(e, "Id"))
            : ordered.ThenBy(e => EF.Property<Guid>(e, "Id"));
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        await Set.AnyAsync(predicate, ct);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default) =>
        predicate is null ? await Set.CountAsync(ct) : await Set.CountAsync(predicate, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Set.AddAsync(entity, ct);

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default) =>
        await Set.AddRangeAsync(entities, ct);

    public void Update(T entity) => Set.Update(entity);

    public void Delete(T entity) => Set.Remove(entity);
}

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Contracts.Specifications;
using Woodshed.Domain.Common;
using Woodshed.Infrastructure.Persistence;
using Woodshed.Infrastructure.Specifications;

namespace Woodshed.Infrastructure.Repositories;

public class RepositoryBase<T>(AppDbContext dbContext) : IAsyncRepository<T> where T : BaseDomainModel
{
    protected readonly AppDbContext _dbContext = dbContext;

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(_dbContext.Set<T>(), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        List<string> includeStrings,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(WithIncludes(includeStrings), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        List<Expression<Func<T, object>>> includes,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(WithIncludes(includes), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(_dbContext.Set<T>(), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        List<string> includeStrings,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(WithIncludes(includeStrings), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        List<Expression<Func<T, object>>> includes,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default)
    {
        return await BuildQuery(WithIncludes(includes), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TResult?> GetFirstAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<TResult>> projection,
        CancellationToken cancellationToken = default)
    {
        return await projection(_dbContext.Set<T>().Where(predicate))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public void AddEntity(T entity)
    {
        _dbContext.Set<T>().Add(entity);
    }

    public void UpdateEntity(T entity)
    {
        _dbContext.Set<T>().Update(entity);
    }

    public void DeleteEntity(T entity)
    {
        _dbContext.Set<T>().Remove(entity);
    }

    public async Task<T?> GetByIdWithSpec(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TResult>> GetAllWithSpec<TResult>(ISpecification<T> specification, Func<IQueryable<T>, IQueryable<TResult>> projection, CancellationToken cancellationToken = default)
    {
        return await projection(ApplySpecification(specification))
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).CountAsync(cancellationToken);
    }

    private IQueryable<T> ApplySpecification(ISpecification<T> specification)
    {
        return SpecificationEvaluator<T>.GetQuery(_dbContext.Set<T>().AsQueryable(), specification);
    }

    private IQueryable<T> WithIncludes(List<string> includeStrings)
    {
        return includeStrings.Aggregate(_dbContext.Set<T>().AsQueryable(), (current, include) => current.Include(include));
    }

    private IQueryable<T> WithIncludes(List<Expression<Func<T, object>>> includes)
    {
        return includes.Aggregate(_dbContext.Set<T>().AsQueryable(), (current, include) => current.Include(include));
    }

    private static IQueryable<T> BuildQuery(
        IQueryable<T> query,
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
        bool enableTracking)
    {
        if (!enableTracking)
            query = query.AsNoTracking();

        if (predicate is not null)
            query = query.Where(predicate);

        if (orderBy is not null)
            query = orderBy(query);

        return query;
    }
}

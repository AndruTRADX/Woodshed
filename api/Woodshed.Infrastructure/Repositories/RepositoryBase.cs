using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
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

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(_dbContext.Set<T>(), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        List<string> includeStrings,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(WithIncludes(includeStrings), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAsync(
        List<Expression<Func<T, object>>> includes,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(WithIncludes(includes), predicate, orderBy, enableTracking)
            .ToListAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(_dbContext.Set<T>(), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        List<string> includeStrings,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(WithIncludes(includeStrings), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetFirstAsync(
        List<Expression<Func<T, object>>> includes,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false)
    {
        return await BuildQuery(WithIncludes(includes), predicate, orderBy, enableTracking)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TResult?> GetFirstAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        IConfigurationProvider configuration,
        CancellationToken cancellationToken,
        object? parameters = null)
    {
        return await _dbContext.Set<T>()
            .Where(predicate)
            .ProjectTo<TResult>(configuration, parameters)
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

    public async Task<T?> GetByIdWithSpec(ISpecification<T> specification, CancellationToken cancellationToken)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> specification, CancellationToken cancellationToken)
    {
        return await ApplySpecification(specification).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TResult>> GetAllWithSpec<TResult>(ISpecification<T> specification, IConfigurationProvider configuration, CancellationToken cancellationToken, object? parameters = null)
    {
        return await ApplySpecification(specification)
            .ProjectTo<TResult>(configuration, parameters)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken)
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

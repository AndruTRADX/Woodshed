using System.Linq.Expressions;
using AutoMapper;
using Woodshed.Application.Contracts.Specifications;
using Woodshed.Domain.Common;

namespace Woodshed.Application.Contracts.Persistence;

public interface IAsyncRepository<T> where T : BaseDomainModel
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<T>> GetAsync(
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );
    Task<IReadOnlyList<T>> GetAsync(
        List<string> includeStrings,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );
    Task<IReadOnlyList<T>> GetAsync(
        List<Expression<Func<T, object>>> includes,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );

    Task<T?> GetFirstAsync(
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );
    Task<T?> GetFirstAsync(
        List<string> includeStrings,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );
    Task<T?> GetFirstAsync(
        List<Expression<Func<T, object>>> includes,
        CancellationToken cancellationToken,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false
    );
    Task<TResult?> GetFirstAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        IConfigurationProvider configuration,
        CancellationToken cancellationToken,
        object? parameters = null);

    void AddEntity(T entity);
    void UpdateEntity(T entity);
    void DeleteEntity(T entity);

    Task<T?> GetByIdWithSpec(ISpecification<T> specification, CancellationToken cancellationToken);
    Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> specification, CancellationToken cancellationToken);
    Task<IReadOnlyList<TResult>> GetAllWithSpec<TResult>(ISpecification<T> specification, IConfigurationProvider configuration, CancellationToken cancellationToken, object? parameters = null);
    Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken);
}

using System.Linq.Expressions;
using Woodshed.Application.Contracts.Specifications;
using Woodshed.Domain.Common;

namespace Woodshed.Application.Contracts.Persistence;

public interface IAsyncRepository<T> where T : BaseDomainModel
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> GetAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );
    Task<IReadOnlyList<T>> GetAsync(
        List<string> includeStrings,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );
    Task<IReadOnlyList<T>> GetAsync(
        List<Expression<Func<T, object>>> includes,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );

    Task<T?> GetFirstAsync(
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );
    Task<T?> GetFirstAsync(
        List<string> includeStrings,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );
    Task<T?> GetFirstAsync(
        List<Expression<Func<T, object>>> includes,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    );
    Task<TResult?> GetFirstAsync<TResult>(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<TResult>> projection,
        CancellationToken cancellationToken = default);

    void AddEntity(T entity);
    void UpdateEntity(T entity);
    void DeleteEntity(T entity);

    Task<T?> GetByIdWithSpec(ISpecification<T> specification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> specification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TResult>> GetAllWithSpec<TResult>(ISpecification<T> specification, Func<IQueryable<T>, IQueryable<TResult>> projection, CancellationToken cancellationToken = default);
    Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
}

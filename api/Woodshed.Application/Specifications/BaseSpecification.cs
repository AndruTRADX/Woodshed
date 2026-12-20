using System.Linq.Expressions;
using Woodshed.Application.Contracts.Specifications;

namespace Woodshed.Application.Specifications;

public class BaseSpecification<T> : ISpecification<T>
{
    private const string SortCreatedAt = "createdAt";
    private const string SortCreatedAtDesc = "createdAtDesc";

    public BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    public BaseSpecification() { }

    public Expression<Func<T, bool>>? Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = [];
    public List<string> IncludeStrings { get; } = [];
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnable { get; private set; }

    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    protected void AddIncludeString(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    protected void AddOrderByDescending(Expression<Func<T, object>> orderByExpression)
    {
        OrderByDescending = orderByExpression;
    }

    protected void ApplyDateSort(string? sort, Expression<Func<T, object>> dateKey, bool newestFirstByDefault)
    {
        var newestFirst = newestFirstByDefault;

        if (string.Equals(sort, SortCreatedAt, StringComparison.OrdinalIgnoreCase))
            newestFirst = false;
        else if (string.Equals(sort, SortCreatedAtDesc, StringComparison.OrdinalIgnoreCase))
            newestFirst = true;

        if (newestFirst)
            AddOrderByDescending(dateKey);
        else
            AddOrderBy(dateKey);
    }

    protected void ApplyPaging(SpecificationParams specParams)
    {
        var skip = (long)specParams.PageSize * (specParams.PageIndex - 1);

        ApplyPaging((int)Math.Min(skip, int.MaxValue), specParams.PageSize);
    }

    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnable = true;
    }
}

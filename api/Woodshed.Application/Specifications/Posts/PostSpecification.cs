using System.Linq.Expressions;
using Woodshed.Domain;

namespace Woodshed.Application.Specifications.Posts;

public class PostSpecification : BaseSpecification<Post>
{
    public PostSpecification(PostSpecificationParams specParams, string? userId) : base(BuildCriteria(specParams, userId))
    {
        ApplyPaging(specParams);

        ApplyDateSort(specParams.Sort, p => p.CreatedAt, newestFirstByDefault: true);
    }

    public static Expression<Func<Post, bool>> BuildCriteria(PostSpecificationParams specParams, string? userId)
    {
        return x =>
            (string.IsNullOrWhiteSpace(specParams.UserId) || x.UserId.Equals(specParams.UserId))
            && (!specParams.IsMyPost || (!string.IsNullOrWhiteSpace(userId) && x.UserId.Equals(userId)));
    }
}

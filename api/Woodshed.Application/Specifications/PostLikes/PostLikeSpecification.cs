using System.Linq.Expressions;
using Woodshed.Domain;

namespace Woodshed.Application.Specifications.PostLikes;

public class PostLikeSpecification : BaseSpecification<PostLike>
{
    public PostLikeSpecification(PostLikeSpecificationParams specParams, string postId) : base(BuildCriteria(postId))
    {
        ApplyPaging(specParams);

        ApplyDateSort(specParams.Sort, p => p.CreatedAt, newestFirstByDefault: true);
    }

    public static Expression<Func<PostLike, bool>> BuildCriteria(string postId)
    {
        return x => x.PostId.Equals(postId);
    }
}

using System.Linq.Expressions;
using Woodshed.Domain;

namespace Woodshed.Application.Specifications.PostComments;

public class PostCommentSpecification : BaseSpecification<PostComment>
{
    public PostCommentSpecification(PostCommentSpecificationParams specParams, string postId) : base(BuildCriteria(specParams, postId))
    {
        ApplyPaging(specParams);

        ApplyDateSort(specParams.Sort, p => p.CreatedAt, newestFirstByDefault: false);
    }

    public static Expression<Func<PostComment, bool>> BuildCriteria(PostCommentSpecificationParams specParams, string postId)
    {
        return x =>
            x.PostId.Equals(postId)
            && (string.IsNullOrWhiteSpace(specParams.UserId) || x.UserId.Equals(specParams.UserId));
    }
}

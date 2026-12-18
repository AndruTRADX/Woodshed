using Woodshed.Domain;

namespace Woodshed.Application.Specifications.PostComments;

public class PostCommentCountSpecification(PostCommentSpecificationParams specParams, string postId)
    : BaseSpecification<PostComment>(PostCommentSpecification.BuildCriteria(specParams, postId))
{ }

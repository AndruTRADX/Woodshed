using Woodshed.Domain;

namespace Woodshed.Application.Specifications.PostLikes;

public class PostLikeCountSpecification(string postId)
    : BaseSpecification<PostLike>(PostLikeSpecification.BuildCriteria(postId))
{ }

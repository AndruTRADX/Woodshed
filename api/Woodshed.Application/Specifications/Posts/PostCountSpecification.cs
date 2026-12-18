using Woodshed.Domain;

namespace Woodshed.Application.Specifications.Posts;

public class PostCountSpecification(PostSpecificationParams specParams, string? userId)
    : BaseSpecification<Post>(PostSpecification.BuildCriteria(specParams, userId))
{ }

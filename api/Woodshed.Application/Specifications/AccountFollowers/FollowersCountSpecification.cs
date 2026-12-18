using Woodshed.Domain;

namespace Woodshed.Application.Specifications.AccountFollowers;

public class FollowersCountSpecification(AccountFollowerSpecificationParams specParams)
    : BaseSpecification<UserFollower>(FollowersSpecification.BuildCriteria(specParams))
{ }

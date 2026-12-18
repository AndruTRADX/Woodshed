using System.Linq.Expressions;
using Woodshed.Domain;

namespace Woodshed.Application.Specifications.AccountFollowers;

public class FollowersSpecification : BaseSpecification<UserFollower>
{
    public FollowersSpecification(AccountFollowerSpecificationParams specParams) : base(BuildCriteria(specParams))
    {
        ApplyPaging(specParams);

        ApplyDateSort(specParams.Sort, x => x.FollowedAt, newestFirstByDefault: true);
    }

    public static Expression<Func<UserFollower, bool>> BuildCriteria(AccountFollowerSpecificationParams specParams)
    {
        return x => x.FolloweeId == specParams.UserId;
    }
}

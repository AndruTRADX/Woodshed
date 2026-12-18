using System.Linq.Expressions;
using Woodshed.Domain;

namespace Woodshed.Application.Specifications.Photos;

public class PhotoSpecification : BaseSpecification<Photo>
{
    public PhotoSpecification(PhotoSpecificationParams specParams) : base(BuildCriteria(specParams))
    {
        ApplyPaging(specParams);

        ApplyDateSort(specParams.Sort, x => x.CreatedAt, newestFirstByDefault: true);
    }

    public static Expression<Func<Photo, bool>> BuildCriteria(PhotoSpecificationParams specParams)
    {
        return x => string.IsNullOrWhiteSpace(specParams.UserId) || x.UserId == specParams.UserId;
    }
}

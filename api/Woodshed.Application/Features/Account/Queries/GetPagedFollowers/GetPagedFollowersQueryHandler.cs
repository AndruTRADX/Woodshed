using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Mappings;
using Woodshed.Application.Models.Response.Account;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Specifications.AccountFollowers;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowers;

public class GetPagedFollowersQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, IUserAccessor userAccessor) : IRequestHandler<GetPagedFollowersQuery, ApiResponse<PagedResponse<FollowerResponse>>>
{
    public async Task<ApiResponse<PagedResponse<FollowerResponse>>> Handle(GetPagedFollowersQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = userAccessor.GetUserId();

        var spec = new FollowersSpecification(request);

        var data = await unitOfWork.Repository<UserFollower>()
            .GetAllWithSpec(spec, mapper.ProjectionTo<UserFollower, FollowerResponse>(currentUserId), cancellationToken);

        var specCount = new FollowersCountSpecification(request);
        var totalCount = await unitOfWork.Repository<UserFollower>().CountAsync(specCount, cancellationToken);

        return new ApiResponse<PagedResponse<FollowerResponse>>(PagedResponse<FollowerResponse>.Create(data, totalCount, request));
    }
}

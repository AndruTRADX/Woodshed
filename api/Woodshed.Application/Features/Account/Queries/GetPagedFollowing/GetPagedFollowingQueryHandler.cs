using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Mappings;
using Woodshed.Application.Models.Response.Account;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Specifications.AccountFollowers;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowing;

public class GetPagedFollowingQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, IUserAccessor userAccessor) : IRequestHandler<GetPagedFollowingQuery, ApiResponse<PagedResponse<FolloweeResponse>>>
{
    public async Task<ApiResponse<PagedResponse<FolloweeResponse>>> Handle(GetPagedFollowingQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = userAccessor.GetUserId();

        var spec = new FollowingSpecification(request);

        var data = await unitOfWork.Repository<UserFollower>()
            .GetAllWithSpec(spec, mapper.ProjectionTo<UserFollower, FolloweeResponse>(currentUserId), cancellationToken);

        var specCount = new FollowingCountSpecification(request);
        var totalCount = await unitOfWork.Repository<UserFollower>().CountAsync(specCount, cancellationToken);

        return new ApiResponse<PagedResponse<FolloweeResponse>>(PagedResponse<FolloweeResponse>.Create(data, totalCount, request));
    }
}

using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Mappings;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.PostLikes;
using Woodshed.Application.Specifications.PostLikes;
using Woodshed.Domain;

namespace Woodshed.Application.Features.PostLikes.Queries.GetPaged;

public class GetPagedPostLikeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserAccessor userAccessor) : IRequestHandler<GetPagedPostLikeQuery, ApiResponse<PagedResponse<PostLikeResponse>>>
{
    public async Task<ApiResponse<PagedResponse<PostLikeResponse>>> Handle(GetPagedPostLikeQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = userAccessor.GetUserId();

        var spec = new PostLikeSpecification(request, request.PostId);

        var data = await unitOfWork.Repository<PostLike>()
            .GetAllWithSpec(spec, mapper.ProjectionTo<PostLike, PostLikeResponse>(currentUserId), cancellationToken);

        var specCount = new PostLikeCountSpecification(request.PostId);
        var totalCount = await unitOfWork.Repository<PostLike>().CountAsync(specCount, cancellationToken);

        return new ApiResponse<PagedResponse<PostLikeResponse>>(PagedResponse<PostLikeResponse>.Create(data, totalCount, request));
    }
}

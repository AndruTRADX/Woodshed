using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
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
            .GetAllWithSpec<PostLikeResponse>(spec, mapper.ConfigurationProvider, cancellationToken, new { currentUserId });

        var specCount = new PostLikeCountSpecification(request.PostId);
        var totalCount = await unitOfWork.Repository<PostLike>().CountAsync(specCount, cancellationToken);

        var totalPages = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(totalCount) / Convert.ToDecimal(request.PageSize)));

        return new ApiResponse<PagedResponse<PostLikeResponse>>(new()
        {
            Count = totalCount,
            Data = data,
            PageCount = totalPages,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
        });
    }
}

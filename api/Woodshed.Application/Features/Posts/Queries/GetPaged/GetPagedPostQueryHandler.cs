using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Mappings;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Posts;
using Woodshed.Application.Specifications.Posts;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Posts.Queries.GetPaged;

public class GetPagedPostQueryHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor, IMapper mapper) : IRequestHandler<GetPagedPostQuery, ApiResponse<PagedResponse<PostResponse>>>
{
    public async Task<ApiResponse<PagedResponse<PostResponse>>> Handle(GetPagedPostQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = userAccessor.GetUserId();
        var spec = new PostSpecification(request, currentUserId);

        var data = await unitOfWork.Repository<Post>()
            .GetAllWithSpec(spec, mapper.ProjectionTo<Post, PostResponse>(currentUserId), cancellationToken);

        var specCount = new PostCountSpecification(request, currentUserId);
        var totalCount = await unitOfWork.Repository<Post>().CountAsync(specCount, cancellationToken);

        return new ApiResponse<PagedResponse<PostResponse>>(PagedResponse<PostResponse>.Create(data, totalCount, request));
    }
}

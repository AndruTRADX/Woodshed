using MediatR;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.PostComments;
using Woodshed.Application.Specifications.PostComments;

namespace Woodshed.Application.Features.PostComments.Queries.GetPaged;

public class GetPagedPostCommentQuery : PostCommentSpecificationParams, IRequest<ApiResponse<PagedResponse<PostCommentResponse>>>
{
    public string PostId { get; set; } = string.Empty;
}

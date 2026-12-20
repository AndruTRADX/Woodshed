using MediatR;
using Woodshed.Application.Models.Response.Account;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Specifications.AccountFollowers;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowers;

public class GetPagedFollowersQuery : AccountFollowerSpecificationParams, IRequest<ApiResponse<PagedResponse<FollowerResponse>>>
{

}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Woodshed.API.Security;
using Woodshed.Application.Features.Account.Commands.AddPhoto;
using Woodshed.Application.Features.Account.Commands.EditAccount;
using Woodshed.Application.Features.Account.Commands.FollowAccount;
using Woodshed.Application.Features.Account.Commands.RemovePhoto;
using Woodshed.Application.Features.Account.Commands.SetMainPhoto;
using Woodshed.Application.Features.Account.Commands.Unfollow;
using Woodshed.Application.Features.Account.Queries.GetById;
using Woodshed.Application.Features.Account.Queries.GetPagedFollowers;
using Woodshed.Application.Features.Account.Queries.GetPagedFollowing;
using Woodshed.Application.Features.Account.Queries.GetPagedPhotos;
using Woodshed.Application.Models.Request.Identity;
using Woodshed.Application.Models.Request.Photos;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Follow;
using Woodshed.Application.Models.Response.Identity;
using Woodshed.Application.Models.Response.Photos;

namespace Woodshed.API.Controllers;

[Authorize]
public class AccountController : BaseApiController
{
    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponse<UserAccountResponse>>> GetById(string userId)
    {
        return await Send(new GetAccountByIdQuery { UserId = userId });
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<UserAccountResponse>>> EditAccount([FromBody] EditAccountRequest request)
    {
        return await Send(new EditAccountCommand { Request = request });
    }

    [HttpPost("photos")]
    [EnableRateLimiting(RateLimitPolicies.Uploads)]
    public async Task<ActionResult<ApiResponse<PhotoResponse>>> AddPhoto([FromForm] AddPhotoRequest request)
    {
        return await Send(new AddPhotoAccountCommand { Request = request });
    }

    [HttpDelete("photos/{photoId}")]
    public async Task<ActionResult<ApiResponse<Unit>>> RemovePhoto(string photoId)
    {
        return await Send(new RemovePhotoAccountCommand { PhotoId = photoId });
    }

    [HttpPut("photos/{photoId}/main")]
    public async Task<ActionResult<ApiResponse<Unit>>> SetMainPhoto(string photoId)
    {
        return await Send(new SetMainPhotoAccountCommand { PhotoId = photoId });
    }

    [HttpGet("{userId}/photos")]
    public async Task<ActionResult<ApiResponse<PagedResponse<PhotoResponse>>>> GetPagedPhotos(string userId, [FromQuery] GetPagedAccountPhotosQuery query)
    {
        query.UserId = userId;
        return await Send(query);
    }

    [HttpPost("{userId}/follow")]
    public async Task<ActionResult<ApiResponse<Unit>>> Follow(string userId)
    {
        return await Send(new FollowAccountCommand { TargetUserId = userId });
    }

    [HttpDelete("{userId}/follow")]
    public async Task<ActionResult<ApiResponse<Unit>>> Unfollow(string userId)
    {
        return await Send(new UnfollowAccountCommand { TargetUserId = userId });
    }

    [HttpGet("{userId}/followers")]
    public async Task<ActionResult<ApiResponse<PagedResponse<FollowerResponse>>>> GetPagedFollowers(string userId, [FromQuery] GetPagedFollowersQuery query)
    {
        query.UserId = userId;
        return await Send(query);
    }

    [HttpGet("{userId}/following")]
    public async Task<ActionResult<ApiResponse<PagedResponse<FolloweeResponse>>>> GetPagedFollowing(string userId, [FromQuery] GetPagedFollowingQuery query)
    {
        query.UserId = userId;
        return await Send(query);
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Identity;
using Woodshed.Domain.Identity;

namespace Woodshed.Infrastructure.Identity;

public class UserAccessor(
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    HubUserContext hubUserContext) : IUserAccessor
{
    private ClaimsPrincipal? CurrentPrincipal => hubUserContext.User ?? httpContextAccessor.HttpContext?.User;

    public async Task<UserResponse?> GetCurrentUserAsync()
    {
        var claimsPrincipal = CurrentPrincipal;

        if (claimsPrincipal == null) return null;

        var user = await userManager.GetUserAsync(claimsPrincipal);

        if (user == null) return null;

        return new UserResponse
        {
            Id = user.Id,
            NickName = user.NickName,
            Email = user.Email,
            Name = user.Name,
            LastName = user.LastName,
            Biography = user.Biography,
            ImageUrl = user.ImageUrl,
            CreatedAt = user.CreatedAt,
        };
    }

    public string GetUserId()
    {
        var userId = CurrentPrincipal?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedException();

        return userId;
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Request.Identity;
using Woodshed.Application.Models.Response.Identity;
using Woodshed.Domain.Identity;

namespace Woodshed.Infrastructure.Identity;

public class AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : IAuthService
{
    public async Task<RegisterUserResponse> RegisterUserAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        var existingEmail = await userManager.FindByEmailAsync(request.Email);

        if (existingEmail is not null) throw new BadRequestException($"User with email \"{request.Email}\" already exists");

        var existingNickName = await userManager.Users
            .FirstOrDefaultAsync(u => u.NickName == request.NickName, cancellationToken);

        if (existingNickName is not null) throw new BadRequestException($"Nickname \"{request.NickName}\" is already taken");

        var user = ApplicationUser.Create(request.Email, request.NickName, request.Name, request.LastName, request.Biography);

        var createResult = await userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            throw new BadRequestException(string.Join(", ", createResult.Errors.Select(e => e.Description)));
        }

        return new RegisterUserResponse
        {
            UserId = new Guid(user.Id)
        };
    }

    public async Task SignOutAsync()
    {
        await signInManager.SignOutAsync();
    }
}

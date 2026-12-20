using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Posts.Commands.Create;

public class CreatePostCommandHandler(IUserAccessor userAccessor, IUnitOfWork unitOfWork) : IRequestHandler<CreatePostCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var post = Post.Create(userId, request.Request.Content);

        unitOfWork.Repository<Post>().AddEntity(post);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ApiResponse<string>(post.Id);
    }
}

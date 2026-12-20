using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Posts.Commands.Update;

public class UpdatePostCommandHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor) : IRequestHandler<UpdatePostCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var post = await unitOfWork.Repository<Post>().GetFirstAsync(predicate: x => x.Id == request.Id, enableTracking: true, cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(Post), request.Id);

        post.Edit(request.Request.Content, userId);

        unitOfWork.Repository<Post>().UpdateEntity(post);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ApiResponse<string>(post.Id);
    }
}

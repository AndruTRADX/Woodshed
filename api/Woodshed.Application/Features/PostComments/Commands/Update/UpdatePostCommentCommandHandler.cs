using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Mappings;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.PostComments;
using Woodshed.Domain;

namespace Woodshed.Application.Features.PostComments.Commands.Update;

public class UpdatePostCommentCommandHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor, IMapper mapper) : IRequestHandler<UpdatePostCommentCommand, ApiResponse<PostCommentResponse>>
{
    public async Task<ApiResponse<PostCommentResponse>> Handle(UpdatePostCommentCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var comment = await unitOfWork.Repository<PostComment>().GetFirstAsync(
            predicate: x => x.Id == request.CommentId && x.PostId == request.PostId,
            enableTracking: true,
            cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(PostComment), request.CommentId);

        comment.Edit(request.Request.Content, userId);

        unitOfWork.Repository<PostComment>().UpdateEntity(comment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await unitOfWork.Repository<PostComment>().GetFirstAsync(
            predicate: x => x.Id == comment.Id,
            projection: mapper.ProjectionTo<PostComment, PostCommentResponse>(userId),
            cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(PostComment), comment.Id);

        return new ApiResponse<PostCommentResponse>(response);
    }
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Features.PostComments.Commands.Create;
using Woodshed.Application.Features.PostComments.Commands.Delete;
using Woodshed.Application.Features.PostComments.Queries.GetPaged;
using Woodshed.Application.Features.Posts.Queries.GetById;
using Woodshed.Application.Models.Request.PostComments;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.PostComments;

namespace Woodshed.API.SignalR;

public interface ICommentClient
{
    Task ReceiveComment(PostCommentResponse comment);
    Task CommentDeleted(string commentId);
}

[Authorize]
public class PostCommentHub(IMediator mediator) : Hub<ICommentClient>
{
    public override async Task OnConnectedAsync()
    {
        var postId = Context.GetHttpContext()?.Request.Query["postId"].ToString();

        if (string.IsNullOrWhiteSpace(postId))
            throw new HubException("A postId is required");

        await SendAndUnwrap(new GetPostByIdQuery { Id = postId });

        await Groups.AddToGroupAsync(Context.ConnectionId, postId);
        await base.OnConnectedAsync();
    }

    public async Task<PagedResponse<PostCommentResponse>> LoadComments(string postId, int pageIndex, int pageSize)
    {
        var query = new GetPagedPostCommentQuery { PostId = postId, PageIndex = pageIndex, PageSize = pageSize };
        return await SendAndUnwrap(query);
    }

    public async Task SendComment(string postId, string content)
    {
        var command = new CreatePostCommentCommand { PostId = postId, Request = new CreatePostCommentRequest { Content = content } };
        var comment = await SendAndUnwrap(command);
        await Clients.Group(postId).ReceiveComment(comment);
    }

    public async Task DeleteComment(string postId, string commentId)
    {
        var command = new DeletePostCommentCommand { PostId = postId, CommentId = commentId };
        await SendAndUnwrap(command);
        await Clients.Group(postId).CommentDeleted(commentId);
    }

    private async Task<T> SendAndUnwrap<T>(IRequest<ApiResponse<T>> request)
    {
        try
        {
            var response = await mediator.Send(request, Context.ConnectionAborted);
            return response.Data!;
        }
        catch (FluentValidation.ValidationException ex)
        {
            throw new HubException(string.Join(" ", ex.Errors.Select(e => e.ErrorMessage).Distinct()));
        }
        catch (Exception ex) when (ex.IsExpected())
        {
            throw new HubException(ex.Message);
        }
    }
}

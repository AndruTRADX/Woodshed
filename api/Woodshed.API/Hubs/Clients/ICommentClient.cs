using Woodshed.Application.Models.Response.PostComments;

namespace Woodshed.API.Hubs.Clients;

public interface ICommentClient
{
    Task ReceiveComment(PostCommentResponse comment);
    Task CommentUpdated(PostCommentResponse comment);
    Task CommentDeleted(string commentId);
}

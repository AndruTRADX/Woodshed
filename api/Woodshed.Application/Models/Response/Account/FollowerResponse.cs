
namespace Woodshed.Application.Models.Response.Account;

public class FollowerResponse
{
    public required DateTime FollowedAt { get; set; }
    public required UserAccountResponse Follower { get; set; }
}

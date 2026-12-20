
namespace Woodshed.Application.Models.Response.Account;

public class FolloweeResponse
{
    public required DateTime FollowedAt { get; set; }
    public required UserAccountResponse Followee { get; set; }
}

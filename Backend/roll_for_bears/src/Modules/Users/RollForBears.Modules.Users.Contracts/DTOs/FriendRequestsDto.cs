namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed record FriendRequestsDto
{
    public List<FriendDto> IncomingFriendRequests = null!;
    public List<FriendDto> OutgoingFriendRequests = null!;
}
namespace RollForBears.Modules.Shared_Kernel.Events;

public record FriendRequestSent (Guid Id, Guid UserUuid, Guid FriendUuid, DateTime TimeStamp) : Event(Id, TimeStamp);
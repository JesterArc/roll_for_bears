namespace RollForBears.Modules.Shared_Kernel.Events;

public record FriendRequestSent (Guid Uuid, Guid UserUuid, Guid FriendUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);
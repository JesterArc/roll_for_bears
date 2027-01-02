namespace RollForBears.Modules.Shared_Kernel.Events;

public record SessionJoinRequested(Guid Uuid, Guid UserUuid, Guid SessionUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);
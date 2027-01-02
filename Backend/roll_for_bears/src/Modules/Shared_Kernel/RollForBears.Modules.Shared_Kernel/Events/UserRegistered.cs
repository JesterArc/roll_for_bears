namespace RollForBears.Modules.Shared_Kernel.Events;

public record UserRegistered(Guid Uuid, Guid UserUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);
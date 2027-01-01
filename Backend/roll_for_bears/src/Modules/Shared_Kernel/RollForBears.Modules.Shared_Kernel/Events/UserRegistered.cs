namespace RollForBears.Modules.Shared_Kernel.Events;

public record UserRegistered(Guid Id, Guid UserUuid, DateTime TimeStamp) : Event(Id, TimeStamp);
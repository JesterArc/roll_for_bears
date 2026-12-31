namespace RollForBears.Modules.Shared_Kernel.Events;

public record UserRegistered(Guid Id, Guid UserUuid) : Event(Id);
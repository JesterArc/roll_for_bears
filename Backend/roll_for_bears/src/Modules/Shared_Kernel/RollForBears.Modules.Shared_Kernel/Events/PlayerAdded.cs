namespace RollForBears.Modules.Shared_Kernel.Events;

public record PlayerAdded(Guid Id, Guid UserUuid, Guid SessionUuid) : Event(Id);
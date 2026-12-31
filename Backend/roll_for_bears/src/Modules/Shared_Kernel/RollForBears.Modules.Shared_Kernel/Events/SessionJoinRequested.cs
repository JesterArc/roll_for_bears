namespace RollForBears.Modules.Shared_Kernel.Events;

public record SessionJoinRequested(Guid Id, Guid UserUuid, Guid SessionUuid) : Event(Id);
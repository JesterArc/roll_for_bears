namespace RollForBears.Modules.Shared_Kernel.Events;

public record SessionBegun (Guid Id, Guid SessionUuid, DateTime TimeStamp) : Event(Id, TimeStamp);
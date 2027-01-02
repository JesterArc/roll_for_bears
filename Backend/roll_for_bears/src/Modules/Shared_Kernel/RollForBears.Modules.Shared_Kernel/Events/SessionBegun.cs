namespace RollForBears.Modules.Shared_Kernel.Events;

public record SessionBegun (Guid Uuid, Guid SessionUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);
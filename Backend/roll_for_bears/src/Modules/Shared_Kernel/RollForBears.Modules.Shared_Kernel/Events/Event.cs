namespace RollForBears.Modules.Shared_Kernel.Events;

public record Event(Guid Uuid, DateTime TimeStamp) : IEvent;
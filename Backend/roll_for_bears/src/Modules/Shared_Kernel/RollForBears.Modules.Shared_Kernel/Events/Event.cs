namespace RollForBears.Modules.Shared_Kernel.Events;

public record Event(Guid Id, DateTime TimeStamp) : IEvent;
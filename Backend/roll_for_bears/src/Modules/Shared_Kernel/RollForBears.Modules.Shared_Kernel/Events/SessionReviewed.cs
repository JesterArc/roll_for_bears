namespace RollForBears.Modules.Shared_Kernel.Events;

public record SessionReviewed(Guid Id, Guid UserUuid, Guid SessionUuid, DateTime TimeStamp) : Event(Id, TimeStamp);
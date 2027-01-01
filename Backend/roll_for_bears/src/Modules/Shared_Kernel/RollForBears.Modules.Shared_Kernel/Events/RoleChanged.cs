namespace RollForBears.Modules.Shared_Kernel.Events;

public record RoleChanged(Guid Id, Guid UserUuid, Guid SessionUuid, DateTime TimeStamp) : Event(Id, TimeStamp);
namespace RollForBears.Modules.Shared_Kernel.Events;

public record RoleChanged(Guid Uuid, Guid UserUuid, Guid SessionUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);
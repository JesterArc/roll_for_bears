using MediatR;

namespace RollForBears.Modules.Shared_Kernel.Events;

public interface IEvent : INotification
{
    Guid Uuid { get; init; }
    DateTime TimeStamp { get; init; }
}
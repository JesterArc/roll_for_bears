using MediatR;

namespace RollForBears.Modules.Shared_Kernel.Events;

public interface IEvent : INotification
{
    Guid Id { get; init; }
    DateTime TimeStamp { get; init; }
}
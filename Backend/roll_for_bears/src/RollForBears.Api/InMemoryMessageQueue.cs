using System.Threading.Channels;
using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Api;

internal sealed class InMemoryMessageQueue
{
    private readonly Channel<IEvent> _channel = Channel.CreateUnbounded<IEvent>();
    
    public ChannelWriter<IEvent> Writer => _channel.Writer;
    public ChannelReader<IEvent> Reader => _channel.Reader;
}
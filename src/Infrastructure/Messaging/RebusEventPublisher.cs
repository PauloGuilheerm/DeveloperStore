namespace DeveloperStore.Infrastructure.Messaging;

using DeveloperStore.Domain.Events;
using Rebus.Bus;

public class RebusEventPublisher : IEventPublisher
{
    private readonly IBus _bus;

    public RebusEventPublisher(IBus bus)
    {
        _bus = bus;
    }

    public async Task PublishAsync(IEnumerable<IDomainEvent> events)
    {
        foreach (var @event in events)
        {
            await _bus.Publish(@event);
        }
    }
}


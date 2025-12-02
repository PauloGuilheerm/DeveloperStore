namespace DeveloperStore.Infrastructure.Messaging;

using DeveloperStore.Domain.Events;

public class SyncTestEventPublisher : IEventPublisher
{
    private readonly IDomainEventDispatcher _dispatcher;

    public SyncTestEventPublisher(IDomainEventDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public async Task PublishAsync(IEnumerable<IDomainEvent> events)
    {
        await _dispatcher.DispatchAsync(events);
    }
}


namespace DeveloperStore.Domain.Events;

public interface IEventPublisher
{
    Task PublishAsync(IEnumerable<IDomainEvent> events);
}


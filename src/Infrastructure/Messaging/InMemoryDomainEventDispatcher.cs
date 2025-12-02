namespace DeveloperStore.Infrastructure.Messaging;

using DeveloperStore.Domain.Events;
using Microsoft.Extensions.DependencyInjection;

public class InMemoryDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _provider;

    public InMemoryDomainEventDispatcher(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events)
    {
        // Criar um escopo para garantir que os handlers sejam resolvidos corretamente
        using var scope = _provider.CreateScope();
        var scopedProvider = scope.ServiceProvider;

        foreach (var domainEvent in events)
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var handlers = scopedProvider.GetServices(handlerType);

            foreach (var handler in handlers)
            {
                if (handler != null)
                {
                    var handleMethod = handlerType.GetMethod("HandleAsync");
                    if (handleMethod != null)
                    {
                        var task = (Task)handleMethod.Invoke(handler, new[] { domainEvent })!;
                        await task;
                    }
                }
            }
        }
    }
}


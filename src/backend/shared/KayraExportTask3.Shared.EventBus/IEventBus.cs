namespace KayraExportTask3.Shared.EventBus;

/// <summary>
/// Interface for event bus operations
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// Publishes an event to the message broker
    /// </summary>
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class, IEvent;

    /// <summary>
    /// Subscribes to an event type
    /// </summary>
    void Subscribe<T, TH>() where T : class, IEvent where TH : class, IEventHandler<T>;

    /// <summary>
    /// Unsubscribes from an event type
    /// </summary>
    void Unsubscribe<T, TH>() where T : class, IEvent where TH : class, IEventHandler<T>;
}

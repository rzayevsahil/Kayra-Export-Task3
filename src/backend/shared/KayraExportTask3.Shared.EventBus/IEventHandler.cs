namespace KayraExportTask3.Shared.EventBus;

/// <summary>
/// Interface for event handlers
/// </summary>
public interface IEventHandler<in T> where T : class, IEvent
{
    Task HandleAsync(T @event, CancellationToken cancellationToken = default);
}

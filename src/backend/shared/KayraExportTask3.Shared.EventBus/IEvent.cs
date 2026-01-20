namespace KayraExportTask3.Shared.EventBus;

/// <summary>
/// Base interface for all events in the event-driven architecture
/// </summary>
public interface IEvent
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
}

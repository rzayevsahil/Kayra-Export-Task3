using KayraExportTask3.Shared.EventBus;

namespace KayraExportTask3.ProductService.Infrastructure.Events;

public class ProductCreatedEvent : IEvent
{
    public Guid Id { get; set; }
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

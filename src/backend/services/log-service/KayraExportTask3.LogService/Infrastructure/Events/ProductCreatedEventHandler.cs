using System.Text.Json;
using KayraExportTask3.LogService.Domain.Entities;
using KayraExportTask3.LogService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.EventBus;
using Microsoft.Extensions.Logging;

namespace KayraExportTask3.LogService.Infrastructure.Events;

public class ProductCreatedEventHandler : IEventHandler<ProductCreatedEvent>
{
    private readonly LogDbContext _context;
    private readonly ILogger<ProductCreatedEventHandler> _logger;

    public ProductCreatedEventHandler(LogDbContext context, ILogger<ProductCreatedEventHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task HandleAsync(ProductCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            var logEntry = new LogEntry
            {
                Id = Guid.NewGuid(),
                Level = "Information",
                Message = $"Product created: {@event.ProductName}",
                Source = "ProductService",
                EventType = nameof(ProductCreatedEvent),
                Timestamp = @event.OccurredOn,
                Properties = JsonSerializer.Serialize(new
                {
                    ProductId = @event.ProductId,
                    ProductName = @event.ProductName,
                    Price = @event.Price,
                    EventId = @event.Id
                })
            };

            _context.LogEntries.Add(logEntry);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Product created event logged: ProductId={ProductId}, ProductName={ProductName}", 
                @event.ProductId, @event.ProductName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling ProductCreatedEvent: {EventId}", @event.Id);
        }
    }
}

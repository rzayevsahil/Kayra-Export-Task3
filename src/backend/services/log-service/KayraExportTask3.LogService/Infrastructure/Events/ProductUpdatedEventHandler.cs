using System.Text.Json;
using KayraExportTask3.LogService.Domain.Entities;
using KayraExportTask3.LogService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.EventBus;
using Microsoft.Extensions.Logging;

namespace KayraExportTask3.LogService.Infrastructure.Events;

public class ProductUpdatedEventHandler : IEventHandler<ProductUpdatedEvent>
{
    private readonly LogDbContext _context;
    private readonly ILogger<ProductUpdatedEventHandler> _logger;

    public ProductUpdatedEventHandler(LogDbContext context, ILogger<ProductUpdatedEventHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task HandleAsync(ProductUpdatedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            var logEntry = new LogEntry
            {
                Id = Guid.NewGuid(),
                Level = "Information",
                Message = $"Product updated: {@event.ProductName}",
                Source = "ProductService",
                EventType = nameof(ProductUpdatedEvent),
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

            _logger.LogInformation("Product updated event logged: ProductId={ProductId}, ProductName={ProductName}", 
                @event.ProductId, @event.ProductName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling ProductUpdatedEvent: {EventId}", @event.Id);
        }
    }
}

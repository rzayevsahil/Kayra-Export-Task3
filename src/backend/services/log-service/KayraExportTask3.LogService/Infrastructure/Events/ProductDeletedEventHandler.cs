using System.Text.Json;
using KayraExportTask3.LogService.Domain.Entities;
using KayraExportTask3.LogService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.EventBus;
using Microsoft.Extensions.Logging;

namespace KayraExportTask3.LogService.Infrastructure.Events;

public class ProductDeletedEventHandler : IEventHandler<ProductDeletedEvent>
{
    private readonly LogDbContext _context;
    private readonly ILogger<ProductDeletedEventHandler> _logger;

    public ProductDeletedEventHandler(LogDbContext context, ILogger<ProductDeletedEventHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task HandleAsync(ProductDeletedEvent @event, CancellationToken cancellationToken = default)
    {
        try
        {
            var logEntry = new LogEntry
            {
                Id = Guid.NewGuid(),
                Level = "Information",
                Message = $"Product deleted: {@event.ProductName}",
                Source = "ProductService",
                EventType = nameof(ProductDeletedEvent),
                Timestamp = @event.OccurredOn,
                Properties = JsonSerializer.Serialize(new
                {
                    ProductId = @event.ProductId,
                    ProductName = @event.ProductName,
                    EventId = @event.Id
                })
            };

            _context.LogEntries.Add(logEntry);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Product deleted event logged: ProductId={ProductId}, ProductName={ProductName}", 
                @event.ProductId, @event.ProductName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling ProductDeletedEvent: {EventId}", @event.Id);
        }
    }
}

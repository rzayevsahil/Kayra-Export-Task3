using KayraExportTask3.ProductService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.Common;
using KayraExportTask3.Shared.EventBus;
using MediatR;

namespace KayraExportTask3.ProductService.Application.Commands;

public class DeleteProductCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    private readonly ProductDbContext _context;
    private readonly IEventBus _eventBus;

    public DeleteProductCommandHandler(ProductDbContext context, IEventBus eventBus)
    {
        _context = context;
        _eventBus = eventBus;
    }

    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product == null)
        {
            return Result.Failure("Product not found.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        var productDeletedEvent = new ProductDeletedEvent
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ProductName = product.Name,
            OccurredOn = DateTime.UtcNow
        };

        await _eventBus.PublishAsync(productDeletedEvent, cancellationToken);

        return Result.Success();
    }
}

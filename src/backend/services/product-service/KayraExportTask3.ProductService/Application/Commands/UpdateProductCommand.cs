using KayraExportTask3.ProductService.Application.DTOs;
using KayraExportTask3.ProductService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.Common;
using KayraExportTask3.Shared.EventBus;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KayraExportTask3.ProductService.Application.Commands;

public class UpdateProductCommand : IRequest<Result<ProductDto>>
{
    public Guid Id { get; set; }
    public UpdateProductRequest Request { get; set; } = null!;
}

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly ProductDbContext _context;
    private readonly IEventBus _eventBus;

    public UpdateProductCommandHandler(ProductDbContext context, IEventBus eventBus)
    {
        _context = context;
        _eventBus = eventBus;
    }

    public async Task<Result<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product == null)
        {
            return Result.Failure<ProductDto>("Product not found.");
        }

        product.Name = request.Request.Name;
        product.Description = request.Request.Description;
        product.Price = request.Request.Price;
        product.Stock = request.Request.Stock;
        product.ImageUrl = request.Request.ImageUrl;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var productUpdatedEvent = new ProductUpdatedEvent
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ProductName = product.Name,
            Price = product.Price,
            OccurredOn = DateTime.UtcNow
        };

        await _eventBus.PublishAsync(productUpdatedEvent, cancellationToken);

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

        return Result.Success(productDto);
    }
}

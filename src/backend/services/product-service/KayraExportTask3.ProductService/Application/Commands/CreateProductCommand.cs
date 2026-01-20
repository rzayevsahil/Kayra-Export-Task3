using KayraExportTask3.ProductService.Application.DTOs;
using KayraExportTask3.ProductService.Domain.Entities;
using KayraExportTask3.ProductService.Infrastructure.Data;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.Shared.Common;
using KayraExportTask3.Shared.EventBus;
using MediatR;

namespace KayraExportTask3.ProductService.Application.Commands;

public class CreateProductCommand : IRequest<Result<ProductDto>>
{
    public CreateProductRequest Request { get; set; } = null!;
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly ProductDbContext _context;
    private readonly IEventBus _eventBus;

    public CreateProductCommandHandler(ProductDbContext context, IEventBus eventBus)
    {
        _context = context;
        _eventBus = eventBus;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Request.Name,
            Description = request.Request.Description,
            Price = request.Request.Price,
            Stock = request.Request.Stock,
            ImageUrl = request.Request.ImageUrl,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        var productCreatedEvent = new ProductCreatedEvent
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ProductName = product.Name,
            Price = product.Price,
            OccurredOn = DateTime.UtcNow
        };

        await _eventBus.PublishAsync(productCreatedEvent, cancellationToken);

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt
        };

        return Result.Success(productDto);
    }
}

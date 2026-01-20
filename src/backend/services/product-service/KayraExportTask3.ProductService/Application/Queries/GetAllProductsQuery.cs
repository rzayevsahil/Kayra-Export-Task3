using KayraExportTask3.ProductService.Application.DTOs;
using KayraExportTask3.ProductService.Infrastructure.Data;
using KayraExportTask3.Shared.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KayraExportTask3.ProductService.Application.Queries;

public class GetAllProductsQuery : IRequest<Result<List<ProductDto>>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<List<ProductDto>>>
{
    private readonly ProductDbContext _context;

    public GetAllProductsQueryHandler(ProductDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _context.Products
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return Result.Success(products);
    }
}

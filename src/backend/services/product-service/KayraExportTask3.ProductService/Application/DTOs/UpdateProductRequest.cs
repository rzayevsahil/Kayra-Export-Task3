using System.ComponentModel.DataAnnotations;

namespace KayraExportTask3.ProductService.Application.DTOs;

public class UpdateProductRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be 0 or greater")]
    public int Stock { get; set; }

    [Url]
    [StringLength(500)]
    public string? ImageUrl { get; set; }
}

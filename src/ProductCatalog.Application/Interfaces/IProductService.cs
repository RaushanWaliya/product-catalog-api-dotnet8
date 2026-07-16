using ProductCatalog.Application.DTOs.Common;
using ProductCatalog.Application.DTOs.Products;

namespace ProductCatalog.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken);
    Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken);
    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken);
    Task DeleteProductAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ItemDto>> GetProductItemsAsync(int id, CancellationToken cancellationToken);
}

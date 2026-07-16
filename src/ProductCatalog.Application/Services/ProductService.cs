using ProductCatalog.Application.DTOs.Common;
using ProductCatalog.Application.DTOs.Products;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Application.Services;

public sealed class ProductService : IProductService
{
    private const int MaxPageSize = 100;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public ProductService(IProductRepository products, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _products = products;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(int pageNumber, int pageSize, string? search, CancellationToken cancellationToken)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (products, totalCount) = await _products.GetPagedAsync(pageNumber, pageSize, search, cancellationToken);
        return new PagedResult<ProductDto>(products.Select(ToDto).ToList(), pageNumber, pageSize, totalCount);
    }

    public async Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);
        return ToDto(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (await _products.ExistsByNameAsync(request.ProductName, null, cancellationToken))
        {
            throw new ConflictException($"Product '{request.ProductName}' already exists.");
        }

        var product = new Product
        {
            ProductName = request.ProductName.Trim(),
            CreatedBy = _currentUser.UserName,
            CreatedOn = DateTime.UtcNow,
            Items = request.Items?.Select(item => new Item { Quantity = item.Quantity }).ToList() ?? new List<Item>()
        };

        await _products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);

        if (await _products.ExistsByNameAsync(request.ProductName, id, cancellationToken))
        {
            throw new ConflictException($"Product '{request.ProductName}' already exists.");
        }

        product.ProductName = request.ProductName.Trim();
        product.ModifiedBy = _currentUser.UserName;
        product.ModifiedOn = DateTime.UtcNow;

        if (request.Items is not null)
        {
            product.Items.Clear();
            foreach (var item in request.Items)
            {
                product.Items.Add(new Item
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity
                });
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(product);
    }

    public async Task DeleteProductAsync(int id, CancellationToken cancellationToken)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);
        _products.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ItemDto>> GetProductItemsAsync(int id, CancellationToken cancellationToken)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);
        return product.Items.Select(ToItemDto).ToList();
    }

    private async Task<Product> GetExistingProductAsync(int id, CancellationToken cancellationToken)
    {
        return await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product with id '{id}' was not found.");
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.ProductName,
            product.CreatedBy,
            product.CreatedOn,
            product.ModifiedBy,
            product.ModifiedOn,
            product.Items.Select(ToItemDto).ToList());
    }

    private static ItemDto ToItemDto(Item item)
    {
        return new ItemDto(item.Id, item.ProductId, item.Quantity);
    }
}

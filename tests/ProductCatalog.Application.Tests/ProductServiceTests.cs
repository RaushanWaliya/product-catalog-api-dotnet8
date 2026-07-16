using Moq;
using ProductCatalog.Application.DTOs.Products;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.Services;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Application.Tests;

public sealed class ProductServiceTests
{
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    public ProductServiceTests()
    {
        _currentUser.Setup(x => x.UserName).Returns("admin");
    }

    [Fact]
    public async Task CreateProductAsync_WhenNameIsUnique_CreatesProduct()
    {
        _products
            .Setup(x => x.ExistsByNameAsync("Keyboard", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = CreateService();

        var result = await service.CreateProductAsync(
            new CreateProductRequest("Keyboard", new[] { new CreateItemRequest(3) }),
            CancellationToken.None);

        Assert.Equal("Keyboard", result.ProductName);
        Assert.Equal("admin", result.CreatedBy);
        Assert.Single(result.Items);
        _products.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_WhenDuplicateName_ThrowsConflict()
    {
        _products
            .Setup(x => x.ExistsByNameAsync("Keyboard", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateProductAsync(new CreateProductRequest("Keyboard", null), CancellationToken.None));
    }

    [Fact]
    public async Task GetProductAsync_WhenMissing_ThrowsNotFound()
    {
        _products
            .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetProductAsync(99, CancellationToken.None));
    }

    private ProductService CreateService()
    {
        return new ProductService(_products.Object, _unitOfWork.Object, _currentUser.Object);
    }
}

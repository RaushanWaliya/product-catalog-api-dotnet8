namespace ProductCatalog.Application.DTOs.Products;

public sealed record CreateProductRequest(string ProductName, IReadOnlyList<CreateItemRequest>? Items);

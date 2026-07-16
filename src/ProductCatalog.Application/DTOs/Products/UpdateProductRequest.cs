namespace ProductCatalog.Application.DTOs.Products;

public sealed record UpdateProductRequest(string ProductName, IReadOnlyList<UpdateItemRequest>? Items);

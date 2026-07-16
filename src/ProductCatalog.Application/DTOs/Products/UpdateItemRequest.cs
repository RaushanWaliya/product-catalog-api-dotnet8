namespace ProductCatalog.Application.DTOs.Products;

public sealed record UpdateItemRequest(int? Id, int Quantity);

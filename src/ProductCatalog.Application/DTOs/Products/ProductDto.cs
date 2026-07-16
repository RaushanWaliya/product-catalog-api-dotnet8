namespace ProductCatalog.Application.DTOs.Products;

public sealed record ProductDto(
    int Id,
    string ProductName,
    string CreatedBy,
    DateTime CreatedOn,
    string? ModifiedBy,
    DateTime? ModifiedOn,
    IReadOnlyList<ItemDto> Items);

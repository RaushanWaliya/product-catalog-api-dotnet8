namespace ProductCatalog.Domain.Entities;

public sealed class RefreshToken
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresOn { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? RevokedOn { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public bool IsActive => RevokedOn is null && ExpiresOn > DateTime.UtcNow;
}

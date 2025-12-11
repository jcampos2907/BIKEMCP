public sealed record Product(
    int Id,
    string Sku,
    string? Name,
    string? Color,
    int Stock,
    decimal Price,
    string? PricesJson = null,
    string? StockJson = null
);
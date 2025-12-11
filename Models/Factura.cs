/// <summary>
/// Represents an invoice line item from the database.
/// Each row is a product line in an invoice.
/// </summary>
public sealed record Factura
{
    /// <summary>
    /// Unique identifier for the invoice line
    /// </summary>
    public Guid IdFac { get; init; }

    /// <summary>
    /// Invoice date
    /// </summary>
    public DateOnly Fecha { get; init; }

    /// <summary>
    /// Product code (SKU) - joins to Maestro.Codigo
    /// </summary>
    public string? Codigo { get; init; }

    /// <summary>
    /// Part number
    /// </summary>
    public string? Parte { get; init; }

    /// <summary>
    /// Product description
    /// </summary>
    public string? Descripcion { get; init; }

    /// <summary>
    /// Line item detail
    /// </summary>
    public string? Detalle { get; init; }

    /// <summary>
    /// Quantity sold
    /// </summary>
    public long? Cantidad { get; init; }

    /// <summary>
    /// Unit price
    /// </summary>
    public decimal? Unidad { get; init; }

    /// <summary>
    /// Invoice number
    /// </summary>
    public string? FacturaNum { get; init; }

    /// <summary>
    /// Box/case quantity
    /// </summary>
    public long? Caja { get; init; }

    /// <summary>
    /// Customer ID
    /// </summary>
    public string? ClienteId { get; init; }

    /// <summary>
    /// Total amount
    /// </summary>
    public decimal? Total { get; init; }

    /// <summary>
    /// Final invoice number
    /// </summary>
    public string? FacturaFinal { get; init; }

    /// <summary>
    /// Invoice identifier
    /// </summary>
    public string? IdentificadorFactura { get; init; }

    /// <summary>
    /// Invoice type
    /// </summary>
    public string? Tipo { get; init; }

    /// <summary>
    /// Discount amount or percentage
    /// </summary>
    public string? Descuento { get; init; }

    /// <summary>
    /// Zoho CRM ID
    /// </summary>
    public string? ZohoId { get; init; }

    /// <summary>
    /// Timestamp when the invoice was uploaded
    /// </summary>
    public DateTime? UploadedAt { get; init; }

    /// <summary>
    /// Salesperson name
    /// </summary>
    public string? Vendedor { get; init; }

    /// <summary>
    /// File path or name
    /// </summary>
    public string? Archivo { get; init; }
}
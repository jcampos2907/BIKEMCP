/// <summary>
/// Summary view of an invoice (grouped by FacturaFinal).
/// Represents a unique invoice with aggregated totals.
/// </summary>
public sealed record InvoiceSummary
{
    /// <summary>
    /// Final invoice number - unique identifier
    /// </summary>
    public string? FacturaFinal { get; init; }

    /// <summary>
    /// Total sum of all lines in the invoice
    /// </summary>
    public decimal Total { get; init; }
}
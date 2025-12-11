using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch all unique invoices for a specific client (grouped by FacturaFinal).
    /// Returns summary data with totals.
    /// </summary>
    public async Task<List<InvoiceSummary>> GetInvoicesByClientAsync(string clienteId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT DISTINCT ""FacturaFinal"", SUM(""Total"") as total 
        FROM ccmbi.""Facturas""
        WHERE ""Cliente_ID"" = @clienteId
        GROUP BY ""FacturaFinal""
        ORDER BY ""FacturaFinal"" DESC;
    ";

        var invoices = new List<InvoiceSummary>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("clienteId", clienteId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            invoices.Add(new InvoiceSummary
            {
                FacturaFinal = reader.IsDBNull(reader.GetOrdinal("FacturaFinal"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("FacturaFinal")),
                Total = reader.GetDecimal(reader.GetOrdinal("total"))
            });
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {invoices.Count} unique invoices for client: {clienteId}");
        return invoices;
    }

    /// <summary>
    /// Fetch all line items for a specific invoice by FacturaFinal.
    /// </summary>
}
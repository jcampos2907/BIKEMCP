using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch all unique invoices for a specific date (grouped by FacturaFinal).
    /// Returns summary data with totals.
    /// </summary>
    public async Task<List<InvoiceSummary>> GetInvoicesByDateAsync(DateOnly fecha, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT DISTINCT ""FacturaFinal"", SUM(""Total"") as total 
        FROM ccmbi.""Facturas""
        WHERE ""Fecha"" = @fecha
        GROUP BY ""FacturaFinal""
        ORDER BY ""FacturaFinal"" DESC;
    ";

        var invoices = new List<InvoiceSummary>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("fecha", fecha.ToDateTime(TimeOnly.MinValue));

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

        Console.Error.WriteLine($"[MCP-DEBUG] Found {invoices.Count} unique invoices for date: {fecha}");
        return invoices;
    }

    /// <summary>
    /// Fetch all unique invoices within a date range (grouped by FacturaFinal).
    /// Returns summary data with totals.
    /// </summary>
    public async Task<List<InvoiceSummary>> GetInvoicesByDateRangeAsync(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT DISTINCT ""FacturaFinal"", SUM(""Total"") as total 
        FROM ccmbi.""Facturas""
        WHERE ""Fecha"" BETWEEN @startDate AND @endDate
        GROUP BY ""FacturaFinal""
        ORDER BY ""FacturaFinal"" DESC;
    ";

        var invoices = new List<InvoiceSummary>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("startDate", startDate.ToDateTime(TimeOnly.MinValue));
        cmd.Parameters.AddWithValue("endDate", endDate.ToDateTime(TimeOnly.MinValue));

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

        Console.Error.WriteLine($"[MCP-DEBUG] Found {invoices.Count} unique invoices between {startDate} and {endDate}");
        return invoices;
    }
}
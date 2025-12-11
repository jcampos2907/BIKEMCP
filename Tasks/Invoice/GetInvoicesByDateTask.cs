using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch all invoice line items for a specific date.
    /// </summary>
    public async Task<List<Factura>> GetInvoicesByDateAsync(DateOnly fecha, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT 
            id_fac,
            ""Fecha"",
            ""Codigo"",
            ""Parte"",
            ""Descripcion"",
            ""Detalle"",
            ""Cantidad"",
            ""Unidad"",
            ""Factura"",
            ""Caja"",
            ""Cliente_ID"",
            ""Total"",
            ""FacturaFinal"",
            ""IdentificadorFactura"",
            tipo,
            ""Descuento"",
            zoho_id,
            uploaded_at,
            ""Vendedor"",
            archivo
        FROM ccmbi.""Facturas""
        WHERE ""Fecha"" = @fecha
        ORDER BY uploaded_at DESC;
    ";

        var facturas = new List<Factura>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("fecha", fecha.ToDateTime(TimeOnly.MinValue));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            facturas.Add(ReadFactura(reader));
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {facturas.Count} invoice lines for date: {fecha}");
        return facturas;
    }

    /// <summary>
    /// Fetch all invoice line items within a date range.
    /// </summary>
    public async Task<List<Factura>> GetInvoicesByDateRangeAsync(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT 
            id_fac,
            ""Fecha"",
            ""Codigo"",
            ""Parte"",
            ""Descripcion"",
            ""Detalle"",
            ""Cantidad"",
            ""Unidad"",
            ""Factura"",
            ""Caja"",
            ""Cliente_ID"",
            ""Total"",
            ""FacturaFinal"",
            ""IdentificadorFactura"",
            tipo,
            ""Descuento"",
            zoho_id,
            uploaded_at,
            ""Vendedor"",
            archivo
        FROM ccmbi.""Facturas""
        WHERE ""Fecha"" BETWEEN @startDate AND @endDate
        ORDER BY ""Fecha"" DESC, uploaded_at DESC;
    ";

        var facturas = new List<Factura>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("startDate", startDate.ToDateTime(TimeOnly.MinValue));
        cmd.Parameters.AddWithValue("endDate", endDate.ToDateTime(TimeOnly.MinValue));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            facturas.Add(ReadFactura(reader));
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {facturas.Count} invoice lines between {startDate} and {endDate}");
        return facturas;
    }
}
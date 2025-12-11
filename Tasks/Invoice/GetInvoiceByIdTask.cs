using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch all line items for a specific invoice by FacturaFinal.
    /// </summary>
    public async Task<List<Factura>> GetInvoiceLinesAsync(string facturaFinal, CancellationToken cancellationToken = default)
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
        WHERE ""FacturaFinal"" = @facturaFinal
        ORDER BY ""Codigo"";
    ";

        var lines = new List<Factura>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("facturaFinal", facturaFinal);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            lines.Add(ReadFactura(reader));
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {lines.Count} line items for invoice: {facturaFinal}");
        return lines;
    }
}
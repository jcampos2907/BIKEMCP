using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch all invoice line items for a specific client.
    /// </summary>
    public async Task<List<Factura>> GetInvoicesByClientAsync(string clienteId, CancellationToken cancellationToken = default)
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
        WHERE ""Cliente_ID"" = @clienteId
        ORDER BY ""Fecha"" DESC;
    ";

        var facturas = new List<Factura>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("clienteId", clienteId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            facturas.Add(ReadFactura(reader));
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {facturas.Count} invoice lines for client: {clienteId}");
        return facturas;
    }
}
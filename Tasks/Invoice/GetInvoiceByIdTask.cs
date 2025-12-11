using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch a specific invoice line item by its ID.
    /// </summary>
    public async Task<Factura?> GetInvoiceByIdAsync(Guid idFac, CancellationToken cancellationToken = default)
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
        WHERE id_fac = @idFac
        LIMIT 1;
    ";

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("idFac", idFac);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            Console.Error.WriteLine($"[MCP-DEBUG] No invoice found with ID: {idFac}");
            return null;
        }

        var factura = ReadFactura(reader);
        Console.Error.WriteLine($"[MCP-DEBUG] Found invoice: {factura.IdentificadorFactura}");
        return factura;
    }
}
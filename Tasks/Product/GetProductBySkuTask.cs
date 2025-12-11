using Npgsql;
using System.Text.Json;
using System.Globalization;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch a single product by SKU.
    /// </summary>
    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT 
            m.""Codigo"", 
            m.""Descripcion"", 
            m.""Color"",
            p.precios,
            i.inventory
        FROM ccmbi.""Maestro"" m
        LEFT JOIN (
            SELECT DISTINCT ON (sku) sku, precios, fecha
            FROM ccmbi.precios
            WHERE sku = @sku
            ORDER BY sku, fecha DESC
        ) p ON m.""Codigo"" = p.sku
        LEFT JOIN (
            SELECT DISTINCT ON (sku) sku, inventory, date
            FROM ccmbi.inventarios
            WHERE sku = @sku
            ORDER BY sku, date DESC
        ) i ON m.""Codigo"" = i.sku
        WHERE m.""Codigo"" = @sku
        LIMIT 1;
    ";

        Console.Error.WriteLine($"[MCP-DEBUG] Executing SQL for SKU: {sku}");

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("sku", sku);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            Console.Error.WriteLine("[MCP-DEBUG] No rows returned for this SKU.");
            return null;
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Row found! Field count: {reader.FieldCount}");

        for (int i = 0; i < reader.FieldCount; i++)
        {
            string colName = reader.GetName(i);
            Type colType = reader.GetFieldType(i);
            bool isNull = reader.IsDBNull(i);
            object value = isNull ? "NULL" : reader.GetValue(i);

            Console.Error.WriteLine($"[MCP-DEBUG] Column {i}: Name='{colName}', Type={colType.Name}, IsNull={isNull}, Value={value}");
        }

        var codigo = reader.GetString(reader.GetOrdinal("Codigo"));
        string? color = reader.IsDBNull(reader.GetOrdinal("Color"))
            ? null
            : reader.GetString(reader.GetOrdinal("Color"));

        string? descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
            ? null
            : reader.GetString(reader.GetOrdinal("Descripcion"));

        // Handle prices
        decimal precio = 0m;
        string? preciosJson = null;

        int preciosOrdinal = reader.GetOrdinal("precios");

        if (!reader.IsDBNull(preciosOrdinal))
        {
            preciosJson = reader.GetString(preciosOrdinal);
            Console.Error.WriteLine($"[MCP-DEBUG] Raw precios JSON: {preciosJson}");

            try
            {
                using var doc = JsonDocument.Parse(preciosJson);

                if (doc.RootElement.TryGetProperty("Publico", out var publicoElement))
                {
                    var precioStr = publicoElement.GetString();
                    Console.Error.WriteLine($"[MCP-DEBUG] Publico string value: '{precioStr}'");

                    if (!string.IsNullOrWhiteSpace(precioStr))
                    {
                        if (decimal.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedPrecio))
                        {
                            precio = parsedPrecio;
                            Console.Error.WriteLine($"[MCP-DEBUG] Successfully parsed precio: {precio}");
                        }
                        else
                        {
                            var cleaned = precioStr.Replace(" ", "").Replace(",", ".");
                            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedPrecio))
                            {
                                precio = parsedPrecio;
                                Console.Error.WriteLine($"[MCP-DEBUG] Parsed precio after cleaning: {precio}");
                            }
                            else
                            {
                                Console.Error.WriteLine($"[MCP-DEBUG] Failed to parse precio string: '{precioStr}'");
                            }
                        }
                    }
                }
                else
                {
                    Console.Error.WriteLine("[MCP-DEBUG] 'Publico' property not found in JSON");
                }
            }
            catch (JsonException ex)
            {
                Console.Error.WriteLine($"[MCP-DEBUG] Failed to parse precios JSON: {ex.Message}");
            }
        }
        else
        {
            Console.Error.WriteLine("[MCP-DEBUG] precios column is NULL - no price data found");
        }

        // Handle inventory/stock
        int totalStock = 0;
        string? stockJson = null;

        int inventoryOrdinal = reader.GetOrdinal("inventory");

        if (!reader.IsDBNull(inventoryOrdinal))
        {
            stockJson = reader.GetString(inventoryOrdinal);
            Console.Error.WriteLine($"[MCP-DEBUG] Raw inventory JSON: {stockJson}");

            try
            {
                using var doc = JsonDocument.Parse(stockJson);

                // Iterate through all locations and sum the stock
                foreach (var location in doc.RootElement.EnumerateObject())
                {
                    Console.Error.WriteLine($"[MCP-DEBUG] Processing location: {location.Name}");

                    if (location.Value.TryGetProperty("stock", out var stockElement))
                    {
                        if (stockElement.TryGetInt32(out var locationStock))
                        {
                            totalStock += locationStock;
                            Console.Error.WriteLine($"[MCP-DEBUG]   Stock at {location.Name}: {locationStock}");
                        }
                    }
                }

                Console.Error.WriteLine($"[MCP-DEBUG] Total stock calculated: {totalStock}");
            }
            catch (JsonException ex)
            {
                Console.Error.WriteLine($"[MCP-DEBUG] Failed to parse inventory JSON: {ex.Message}");
            }
        }
        else
        {
            Console.Error.WriteLine("[MCP-DEBUG] inventory column is NULL - no stock data found");
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Final precio value: {precio}");
        Console.Error.WriteLine($"[MCP-DEBUG] Final stock value: {totalStock}");

        return new Product(
            Id: 0,
            Sku: codigo,
            Name: descripcion,
            Color: color,
            Stock: totalStock,
            Price: precio,
            PricesJson: preciosJson,
            StockJson: stockJson
        );
    }
}
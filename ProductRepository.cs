using Npgsql;

/// <summary>
/// Repository responsible for reading/writing product data in PostgreSQL.
/// This does NOT cache products; it just knows how to talk to the DB.
/// </summary>
public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository()
    {
        // You can rename PG_CONNECTION to whatever you prefer.
        _connectionString = Environment.GetEnvironmentVariable("PG_CONNECTION")
            ?? throw new InvalidOperationException(
                "Environment variable PG_CONNECTION is not set. " +
                "Set it to a valid PostgreSQL connection string.");
    }

    private NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connectionString);

    /// <summary>
    /// Example: fetch a single product by SKU.
    /// Adjust table/column names to match your schema.
    /// </summary>
    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT m.""Codigo"", m.""Descripcion"", p.precio
        FROM ccmbi.""Maestro"" m
        LEFT JOIN (
            SELECT sku, precio 
            FROM ccmbi.precios 
            WHERE fecha = CURRENT_DATE
        ) p ON m.""Codigo"" = p.sku
        WHERE m.""Codigo"" = @sku
        LIMIT 1;
    ";

        // Log the SQL query (stderr only)
        Console.Error.WriteLine($"[MCP-DEBUG] Executing SQL:\n{sql}");
        Console.Error.WriteLine($"[MCP-DEBUG] Parameter sku = {sku}");

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("sku", sku);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            Console.Error.WriteLine("[MCP-DEBUG] No rows returned");
            return null;
        }

        // Log entire row (dynamic + safe)
        for (int i = 0; i < reader.FieldCount; i++)
        {
            string column = reader.GetName(i);
            object value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i);
            Console.Error.WriteLine($"[MCP-DEBUG] {column} = {value}");
        }

        var codigo = reader.GetString(reader.GetOrdinal("Codigo"));
        var descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
            ? null
            : reader.GetString(reader.GetOrdinal("Descripcion"));
        var precio = reader.IsDBNull(reader.GetOrdinal("precio"))
            ? 0m
            : reader.GetDecimal(reader.GetOrdinal("precio"));

        return new Product(
            Id: 0,              // Add this to SELECT when ready
            Sku: codigo,
            Name: descripcion,
            Stock: 0,           // Add this when you join inventarios
            Price: precio
        );
    }


    /// <summary>
    /// Example: list products with a simple search on name or SKU.
    /// </summary>
    public async Task<IReadOnlyList<Product>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT id, sku, name, stock, price
            FROM products
            WHERE sku ILIKE '%' || @q || '%'
               OR name ILIKE '%' || @q || '%'
            ORDER BY name ASC;
        ";

        var results = new List<Product>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("q", query);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new Product(
                Id: reader.GetInt32(reader.GetOrdinal("id")),
                Sku: reader.GetString(reader.GetOrdinal("sku")),
                Name: reader.GetString(reader.GetOrdinal("name")),
                Stock: reader.GetInt32(reader.GetOrdinal("stock")),
                Price: reader.GetDecimal(reader.GetOrdinal("price"))
            ));
        }

        return results;
    }

    /// <summary>
    /// Example: update stock for a product by SKU.
    /// </summary>
    public async Task<int> UpdateStockAsync(string sku, int newStock, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            UPDATE products
            SET stock = @stock
            WHERE sku = @sku;
        ";

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("sku", sku);
        cmd.Parameters.AddWithValue("stock", newStock);

        var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
        return rows; // rows affected
    }
}

/// <summary>
/// Simple product model matching the example queries.
/// Adjust fields as needed to match your real table.
/// </summary>
public sealed record Product(
    int Id,
    string Sku,
    string Name,
    int Stock,
    decimal Price
);

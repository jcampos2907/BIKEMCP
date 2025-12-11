using Npgsql;

public partial class CCMRepository
{
    private readonly string _connectionString;

    public CCMRepository()
    {
        _connectionString = Environment.GetEnvironmentVariable("PG_CONNECTION") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            Console.Error.WriteLine("[MCP-ERROR] PG_CONNECTION is not set or is empty. " +
                                    "Make sure .env is loaded and contains PG_CONNECTION.");
            throw new InvalidOperationException("PG_CONNECTION is not set.");
        }

        Console.Error.WriteLine("[MCP-DEBUG] ProductRepository initialized with PG_CONNECTION.");
    }

    private NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
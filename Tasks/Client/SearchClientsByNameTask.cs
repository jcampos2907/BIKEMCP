using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Search for clients by name (partial match, case-insensitive).
    /// </summary>
    public async Task<List<Client>> SearchClientsByNameAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        const string sql = @"
        SELECT 
            ""ClienteID"",
            COALESCE(cl.nombre || ' ' || cl.primer_apellido, cs.""Nombre"") as ""Nombre"",
            coalesce(tc.""Tipo"", cast(""IdTipo"" as text)) as ""IdTipo"",
            coalesce(cl.cedula ,""Identificacion"") as ""Identificacion"",
            ""Tel1"",
            ""Tel2"",
            ""Tel3"",
            ""Tel4"",
            ""Tel_SMS"",
            ""Email_FE"",
            ""Email1"",
            ""Email2"",
            ""Email3"",
            ""Email4"",
            coalesce(NULLIF(cs.""Pais"", '-'), 'COSTA RICA') as ""Pais"",
			COALESCE(NULLIF(CAST(""Provincia"" AS TEXT), '0'), cl.direccion ->> 'provincia', 'Unknown') AS ""Provincia"",
			COALESCE(NULLIF(CAST(""Canton"" AS TEXT), '-'), cl.direccion ->> 'canton', 'Unknown') AS ""Canton"",
			COALESCE(NULLIF(CAST(""Distrito"" AS TEXT), '-'), cl.direccion ->> 'distrito', 'Unknown') AS ""Distrito"",
            cl.dob as dob,
            cl.direccion as location_json
        FROM ccmbi.""Clientes_Sirett"" cs
        left join ccmbi.clientes_location cl on cl.sirett_id = cs.""ClienteID""
        left join ccmbi.""Tipos_Cedula"" tc on tc.id  = cs.""IdTipo""
        WHERE cs.""Nombre"" ILIKE @searchTerm
        ORDER BY cs.""Nombre""
        LIMIT 100;
    ";

        var clients = new List<Client>();

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("searchTerm", $"%{searchTerm}%");

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            clients.Add(ReadClient(reader));
        }

        Console.Error.WriteLine($"[MCP-DEBUG] Found {clients.Count} clients matching: {searchTerm}");
        return clients;
    }
}
using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Fetch a client by their identification number.
    /// </summary>
    public async Task<Client?> GetClientByIdentificationAsync(string identificacion, CancellationToken cancellationToken = default)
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
        WHERE cs.""Identificacion"" = @identificacion
        LIMIT 1;
    ";

        await using var conn = CreateConnection();
        await conn.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("identificacion", identificacion);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            Console.Error.WriteLine($"[MCP-DEBUG] No client found with identification: {identificacion}");
            return null;
        }

        var client = ReadClient(reader);
        Console.Error.WriteLine($"[MCP-DEBUG] Found client: {client.Nombre}");
        return client;
    }
}
using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Helper method to read a Client from a data reader.
    /// </summary>
    private static Client ReadClient(NpgsqlDataReader reader)
    {
        return new Client
        {
            ClienteId = reader.GetString(reader.GetOrdinal("ClienteID")),
            Nombre = reader.IsDBNull(reader.GetOrdinal("Nombre"))
                ? null
                : reader.GetString(reader.GetOrdinal("Nombre")),
            IdTipo = reader.IsDBNull(reader.GetOrdinal("IdTipo"))
                ? null
                : reader.GetString(reader.GetOrdinal("IdTipo")),
            Identificacion = reader.IsDBNull(reader.GetOrdinal("Identificacion"))
                ? null
                : reader.GetString(reader.GetOrdinal("Identificacion")),
            Tel1 = reader.IsDBNull(reader.GetOrdinal("Tel1"))
                ? null
                : reader.GetString(reader.GetOrdinal("Tel1")),
            Tel2 = reader.IsDBNull(reader.GetOrdinal("Tel2"))
                ? null
                : reader.GetString(reader.GetOrdinal("Tel2")),
            Tel3 = reader.IsDBNull(reader.GetOrdinal("Tel3"))
                ? null
                : reader.GetString(reader.GetOrdinal("Tel3")),
            Tel4 = reader.IsDBNull(reader.GetOrdinal("Tel4"))
                ? null
                : reader.GetString(reader.GetOrdinal("Tel4")),
            TelSms = reader.IsDBNull(reader.GetOrdinal("Tel_SMS"))
                ? null
                : reader.GetString(reader.GetOrdinal("Tel_SMS")),
            EmailFE = reader.IsDBNull(reader.GetOrdinal("Email_FE"))
                ? null
                : reader.GetString(reader.GetOrdinal("Email_FE")),
            Email1 = reader.IsDBNull(reader.GetOrdinal("Email1"))
                ? null
                : reader.GetString(reader.GetOrdinal("Email1")),
            Email2 = reader.IsDBNull(reader.GetOrdinal("Email2"))
                ? null
                : reader.GetString(reader.GetOrdinal("Email2")),
            Email3 = reader.IsDBNull(reader.GetOrdinal("Email3"))
                ? null
                : reader.GetString(reader.GetOrdinal("Email3")),
            Email4 = reader.IsDBNull(reader.GetOrdinal("Email4"))
                ? null
                : reader.GetString(reader.GetOrdinal("Email4")),
            Pais = reader.IsDBNull(reader.GetOrdinal("Pais"))
                ? null
                : reader.GetString(reader.GetOrdinal("Pais")),
            Provincia = reader.IsDBNull(reader.GetOrdinal("Provincia"))
                ? null
                : reader.GetString(reader.GetOrdinal("Provincia")),
            Canton = reader.IsDBNull(reader.GetOrdinal("Canton"))
                ? null
                : reader.GetString(reader.GetOrdinal("Canton")),
            Distrito = reader.IsDBNull(reader.GetOrdinal("Distrito"))
                ? null
                : reader.GetString(reader.GetOrdinal("Distrito")),

            Dob = reader.IsDBNull(reader.GetOrdinal("dob"))
                ? null
                : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("dob"))),

            LocationJson = reader.IsDBNull(reader.GetOrdinal("location_json"))
                ? null
                : reader.GetString(reader.GetOrdinal("location_json"))
        };
    }
}
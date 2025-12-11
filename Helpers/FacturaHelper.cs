using Npgsql;

public partial class CCMRepository
{
    /// <summary>
    /// Helper method to read a Factura from a data reader.
    /// </summary>
    private static Factura ReadFactura(NpgsqlDataReader reader)
    {
        return new Factura
        {
            IdFac = reader.GetGuid(reader.GetOrdinal("id_fac")),
            Fecha = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("Fecha"))),
            Codigo = reader.IsDBNull(reader.GetOrdinal("Codigo"))
                ? null
                : reader.GetString(reader.GetOrdinal("Codigo")),
            Parte = reader.IsDBNull(reader.GetOrdinal("Parte"))
                ? null
                : reader.GetString(reader.GetOrdinal("Parte")),
            Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                ? null
                : reader.GetString(reader.GetOrdinal("Descripcion")),
            Detalle = reader.IsDBNull(reader.GetOrdinal("Detalle"))
                ? null
                : reader.GetString(reader.GetOrdinal("Detalle")),
            Cantidad = reader.IsDBNull(reader.GetOrdinal("Cantidad"))
                ? null
                : reader.GetInt64(reader.GetOrdinal("Cantidad")),
            Unidad = reader.IsDBNull(reader.GetOrdinal("Unidad"))
                ? null
                : reader.GetDecimal(reader.GetOrdinal("Unidad")),
            FacturaNum = reader.IsDBNull(reader.GetOrdinal("Factura"))
                ? null
                : reader.GetString(reader.GetOrdinal("Factura")),
            Caja = reader.IsDBNull(reader.GetOrdinal("Caja"))
                ? null
                : reader.GetInt64(reader.GetOrdinal("Caja")),
            ClienteId = reader.IsDBNull(reader.GetOrdinal("Cliente_ID"))
                ? null
                : reader.GetString(reader.GetOrdinal("Cliente_ID")),
            Total = reader.IsDBNull(reader.GetOrdinal("Total"))
                ? null
                : reader.GetDecimal(reader.GetOrdinal("Total")),
            FacturaFinal = reader.IsDBNull(reader.GetOrdinal("FacturaFinal"))
                ? null
                : reader.GetString(reader.GetOrdinal("FacturaFinal")),
            IdentificadorFactura = reader.IsDBNull(reader.GetOrdinal("IdentificadorFactura"))
                ? null
                : reader.GetString(reader.GetOrdinal("IdentificadorFactura")),
            Tipo = reader.IsDBNull(reader.GetOrdinal("tipo"))
                ? null
                : reader.GetString(reader.GetOrdinal("tipo")),
            Descuento = reader.IsDBNull(reader.GetOrdinal("Descuento"))
                ? null
                : reader.GetString(reader.GetOrdinal("Descuento")),
            ZohoId = reader.IsDBNull(reader.GetOrdinal("zoho_id"))
                ? null
                : reader.GetString(reader.GetOrdinal("zoho_id")),
            UploadedAt = reader.IsDBNull(reader.GetOrdinal("uploaded_at"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("uploaded_at")),
            Vendedor = reader.IsDBNull(reader.GetOrdinal("Vendedor"))
                ? null
                : reader.GetString(reader.GetOrdinal("Vendedor")),
            Archivo = reader.IsDBNull(reader.GetOrdinal("archivo"))
                ? null
                : reader.GetString(reader.GetOrdinal("archivo"))
        };
    }
}
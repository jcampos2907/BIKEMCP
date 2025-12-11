/// <summary>
/// Represents a client from the Clientes_Sirett table.
/// </summary>
public sealed record Client
{
    /// <summary>
    /// Unique client identifier
    /// </summary>
    public string ClienteId { get; init; } = string.Empty;

    /// <summary>
    /// Client name
    /// </summary>
    public string? Nombre { get; init; }

    /// <summary>
    /// ID type (e.g., Cédula, Pasaporte, DIMEX)
    /// </summary>
    public string? IdTipo { get; init; }

    /// <summary>
    /// Identification number
    /// </summary>
    public string? Identificacion { get; init; }

    /// <summary>
    /// Phone number 1
    /// </summary>
    public string? Tel1 { get; init; }

    /// <summary>
    /// Phone number 2
    /// </summary>
    public string? Tel2 { get; init; }

    /// <summary>
    /// Phone number 3
    /// </summary>
    public string? Tel3 { get; init; }

    /// <summary>
    /// Phone number 4
    /// </summary>
    public string? Tel4 { get; init; }

    /// <summary>
    /// SMS phone number
    /// </summary>
    public string? TelSms { get; init; }

    /// <summary>
    /// Electronic invoice email
    /// </summary>
    public string? EmailFE { get; init; }

    /// <summary>
    /// Email address 1
    /// </summary>
    public string? Email1 { get; init; }

    /// <summary>
    /// Email address 2
    /// </summary>
    public string? Email2 { get; init; }

    /// <summary>
    /// Email address 3
    /// </summary>
    public string? Email3 { get; init; }

    /// <summary>
    /// Email address 4
    /// </summary>
    public string? Email4 { get; init; }

    /// <summary>
    /// Country
    /// </summary>
    public string? Pais { get; init; }

    /// <summary>
    /// Province code
    /// </summary>
    public string? Provincia { get; init; }

    /// <summary>
    /// Canton/County
    /// </summary>
    public string? Canton { get; init; }

    /// <summary>
    /// District
    /// </summary>
    public string? Distrito { get; init; }

    public string? LocationJson { get; init; }

    public DateOnly? Dob { get; init; }

}
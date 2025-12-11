using ModelContextProtocol.Server;
using System.ComponentModel;

namespace BikeMCP;

[McpServerToolType]
public static class ClientTools
{
    [McpServerTool]
    [Description("Fetch a client by their ClienteID.")]
    public static async Task<object> GetClientById(
        CCMRepository repo,
        [Description("ClienteID to search for.")] string clienteId)
    {
        try
        {
            var client = await repo.GetClientByIdAsync(clienteId);

            if (client is null)
            {
                return new
                {
                    found = false,
                    clienteId,
                    message = "No client found with this ID."
                };
            }

            return new
            {
                found = true,
                client
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetClientById");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetClientById.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Search for clients by name (partial match, case-insensitive). Returns up to 100 results.")]
    public static async Task<object> SearchClientsByName(
        CCMRepository repo,
        [Description("Name or partial name to search for.")] string searchTerm)
    {
        try
        {
            var clients = await repo.SearchClientsByNameAsync(searchTerm);

            return new
            {
                found = clients.Count > 0,
                count = clients.Count,
                searchTerm,
                clients
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in SearchClientsByName");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in SearchClientsByName.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Fetch a client by their identification number (Cédula, Pasaporte, DIMEX, etc.).")]
    public static async Task<object> GetClientByIdentification(
        CCMRepository repo,
        [Description("Identification number to search for.")] string identificacion)
    {
        try
        {
            var client = await repo.GetClientByIdentificationAsync(identificacion);

            if (client is null)
            {
                return new
                {
                    found = false,
                    identificacion,
                    message = "No client found with this identification number."
                };
            }

            return new
            {
                found = true,
                client
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetClientByIdentification");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetClientByIdentification.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }
}